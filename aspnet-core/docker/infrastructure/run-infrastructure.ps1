docker network rm its

docker network create its
docker-compose -f docker-compose.infrastructure.yml up -d

docker logs -f mssqlDb_container
