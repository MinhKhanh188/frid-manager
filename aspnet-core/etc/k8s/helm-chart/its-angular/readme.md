Install using;

```bash
helm upgrade --install anz its-angular
```

Uninstall all charts

```bash
helm uninstall anz
```

## Create Images

### run in the aspnet-core folder
```bash
docker build -t its-host -f src\ITS.Web.Host\Dockerfile .
docker build -t its-migrator -f src\ITS.Migrator\Dockerfile .
```

### run in the angular folder
```bash
docker build -t its-angular -f Dockerfile . 
```
