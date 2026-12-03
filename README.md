# JobRadar

POC de veille technologique : analyse d'offres Google Jobs via SerpApi et visualisation des compétences IT les plus demandées. Le projet ne stocke ni CV, ni profil, ni historique de recherche personnel.

## Démarrage local

Dans un premier terminal :

```bash
cd src/JobRadar.Api
ASPNETCORE_URLS=http://127.0.0.1:5055 dotnet run --no-launch-profile
```

Dans un second terminal :

```bash
cd src/jobradar-web
npm start -- --host 127.0.0.1 --port 4200
```

Ouvrir ensuite `http://127.0.0.1:4200`.

## SerpApi (facultatif)

Par défaut, l'application s'exécute en **mode démo** avec un jeu de données local. Pour activer Google Jobs sans écrire la clé dans un fichier ni la partager :

```bash
read -s "SERPAPI_API_KEY?Clé SerpApi : " # zsh sur macOS
echo
export SERPAPI_API_KEY
```

Lancer ensuite l'API depuis ce même terminal. La clé n'est jamais renvoyée par l'API ni affichée par l'interface.

Chaque recherche réelle est envoyée à SerpApi et peut compter dans votre quota. Le bouton d'analyse effectue actuellement une seconde recherche. L'analyse des technologies repose sur des mots-clés et reste indicative ; elle n'utilise pas encore de modèle d'IA.

Le fournisseur est abstrait par `IJobsProvider` : `DemoJobsProvider` est sélectionné sans clé et `SerpApiGoogleJobsProvider` est sélectionné automatiquement lorsqu'une clé est fournie.

## Vérifications

```bash
dotnet build JobRadar.slnx
cd src/jobradar-web && npm run build && npm test -- --watch=false
```

Ollama a été détecté sur cette machine. L'intégration d'un modèle Qwen peut être ajoutée ultérieurement comme fournisseur d'analyse, sans être nécessaire au POC de veille.
