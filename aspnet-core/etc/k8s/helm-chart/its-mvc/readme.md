Install using;

```bash
helm upgrade --install anz its-mvc
```

Uninstall all charts

```bash
helm uninstall anz
```

## Create Images

```bash
docker build -t its-mvc -f src\ITS.Web.Mvc\Dockerfile .
docker build -t its-migrator -f src\ITS.Migrator\Dockerfile .
```
