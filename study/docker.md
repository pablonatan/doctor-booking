ORACLE_PASSWORD=OraclePass123
APP_USER_PASSWORD=BookingPass123

´´´
docker run -d --name oracle-free \
 -p 1521:1521 \
 -e ORACLE_PASSWORD=OraclePass123 \
 -e APP_USER=booking \
 -e APP_USER_PASSWORD=BookingPass123 \
 -v oracle-data:/opt/oracle/oradata \
 gvenzl/oracle-free
´´´

Connect to docker: docker exec -it oracle-free sqlplus booking/BookingPass123@FREEPDB1
