using System.Net;
using System.Text;
using System.Text.Json;
using GestionEtudiant.Controllers;
using GestionEtudiant.Models;

namespace GestionEtudiant.Api;

public sealed class ApiRestServer
{
	private readonly HttpListener _listener;
	private readonly EtudiantController _etudiantController;
	private readonly List<Filiere> _filieres = new();
	private readonly List<Matiere> _matieres = new();
	private readonly JsonSerializerOptions _jsonOptions = new()
	{
		PropertyNameCaseInsensitive = true,
		WriteIndented = true
	};
	private int _nextFiliereId = 1;
	private int _nextMatiereId = 1;
	private CancellationTokenSource? _cts;

	public ApiRestServer(EtudiantController etudiantController, string prefix = "http://localhost:5000/")
	{
		_etudiantController = etudiantController ?? throw new ArgumentNullException(nameof(etudiantController));
		_listener = new HttpListener();
		_listener.Prefixes.Add(prefix);
	}

	public Task StartAsync(CancellationToken cancellationToken = default)
	{
		_cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		_listener.Start();
		return Task.Run(() => ListenLoopAsync(_cts.Token), _cts.Token);
	}

	public void Stop()
	{
		_cts?.Cancel();
		if (_listener.IsListening)
		{
			_listener.Stop();
		}
		_listener.Close();
	}

	private async Task ListenLoopAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			HttpListenerContext? context = null;
			try
			{
				context = await _listener.GetContextAsync().WaitAsync(token);
				await HandleRequestAsync(context);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex)
			{
				if (context != null)
				{
					await WriteJsonAsync(context.Response, 500, new { error = ex.Message });
				}
			}
		}
	}

	private async Task HandleRequestAsync(HttpListenerContext context)
	{
		var request = context.Request;
		var response = context.Response;
		string method = request.HttpMethod.ToUpperInvariant();
		string path = (request.Url?.AbsolutePath ?? "/").TrimEnd('/').ToLowerInvariant();
		if (string.IsNullOrEmpty(path)) path = "/";

		try
		{
			// Routes Étudiants (branchées sur EtudiantController)
			if (path == "/api/etudiants" && method == "GET")
			{
				string? motCle = request.QueryString["motCle"];
				int? ageMin = int.TryParse(request.QueryString["ageMinimum"], out int a) ? a : null;
				var result = (motCle != null || ageMin != null)
					? _etudiantController.Rechercher(motCle, ageMin)
					: _etudiantController.Lister();
				await WriteJsonAsync(response, 200, result);
				return;
			}

			if (path.StartsWith("/api/etudiants/") && int.TryParse(path["/api/etudiants/".Length..], out int etudiantId))
			{
				if (method == "GET")
				{
					try
					{
						var etudiant = _etudiantController.RechercherParId(etudiantId);
						await WriteJsonAsync(response, 200, etudiant);
					}
					catch (KeyNotFoundException)
					{
						await WriteJsonAsync(response, 404, new { error = "Étudiant introuvable", id = etudiantId });
					}
					return;
				}

				if (method == "DELETE")
				{
					_etudiantController.Supprimer(etudiantId);
					await WriteJsonAsync(response, 200, new { message = "Étudiant supprimé", id = etudiantId });
					return;
				}
			}

			if (path == "/api/etudiants" && method == "POST")
			{
				var etudiant = await ReadJsonAsync<Etudiant>(request);
				if (etudiant == null)
				{
					await WriteJsonAsync(response, 400, new { error = "Corps JSON invalide" });
					return;
				}
				_etudiantController.Ajouter(etudiant);
				await WriteJsonAsync(response, 201, etudiant);
				return;
			}

			// Routes Filières (en mémoire)
			if (path == "/api/filieres" && method == "GET")
			{
				await WriteJsonAsync(response, 200, _filieres);
				return;
			}

			if (path == "/api/filieres" && method == "POST")
			{
				var filiere = await ReadJsonAsync<Filiere>(request);
				if (filiere == null)
				{
					await WriteJsonAsync(response, 400, new { error = "Corps JSON invalide" });
					return;
				}
				filiere.id = _nextFiliereId++;
				_filieres.Add(filiere);
				await WriteJsonAsync(response, 201, filiere);
				return;
			}

			// Routes Matières (en mémoire)
			if (path == "/api/matieres" && method == "GET")
			{
				await WriteJsonAsync(response, 200, _matieres);
				return;
			}

			if (path == "/api/matieres" && method == "POST")
			{
				var matiere = await ReadJsonAsync<Matiere>(request);
				if (matiere == null)
				{
					await WriteJsonAsync(response, 400, new { error = "Corps JSON invalide" });
					return;
				}
				matiere.id = _nextMatiereId++;
				_matieres.Add(matiere);
				await WriteJsonAsync(response, 201, matiere);
				return;
			}

			await WriteJsonAsync(response, 404, new { error = "Route introuvable", path, method });
		}
		catch (KeyNotFoundException ex)
		{
			await WriteJsonAsync(response, 404, new { error = ex.Message });
		}
		catch (Exception ex)
		{
			await WriteJsonAsync(response, 400, new { error = ex.Message });
		}
	}

	private async Task<T?> ReadJsonAsync<T>(HttpListenerRequest request)
	{
		using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
		string body = await reader.ReadToEndAsync();
		if (string.IsNullOrWhiteSpace(body)) return default;
		return JsonSerializer.Deserialize<T>(body, _jsonOptions);
	}

	private async Task WriteJsonAsync(HttpListenerResponse response, int statusCode, object payload)
	{
		response.StatusCode = statusCode;
		response.ContentType = "application/json; charset=utf-8";
		string json = JsonSerializer.Serialize(payload, _jsonOptions);
		byte[] bytes = Encoding.UTF8.GetBytes(json);
		response.ContentLength64 = bytes.Length;
		await response.OutputStream.WriteAsync(bytes);
		response.OutputStream.Close();
	}
}