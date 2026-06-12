docker-compose -f docker-compose.migrator.yml up -d
docker logs -f itsmigrator_container
docker container rm itsmigrator_container