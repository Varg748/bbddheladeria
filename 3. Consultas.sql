-- 1. Listar todos los registros de la tabla Ubigeo
SELECT * FROM Ubigeo;

-- 2. Listar todos los registros donde el código ubigeo sea igual a 23 (Tacna)
SELECT * FROM Ubigeo WHERE cod_ubigeo = '23';

-- 3. Listar los departamentos, sus provincias y distritos (Corregido: INNER JOIN explícito)
SELECT dep.cod_ubigeo, dep.descripcion as 'Departamento',        
       prov.cod_ubigeo, prov.descripcion as 'Provincia',
       dis.cod_ubigeo, dis.descripcion as 'Distrito'
FROM Ubigeo AS dis
INNER JOIN Ubigeo AS prov ON dis.cod_ubigeo_sup = prov.cod_ubigeo
INNER JOIN Ubigeo AS dep ON prov.cod_ubigeo_sup = dep.cod_ubigeo;

-- 4. Listar Provincias y distritos de TACNA (Corregido: INNER JOIN y operador de igualdad)
SELECT dep.cod_ubigeo, dep.descripcion as 'Departamento',        
       prov.cod_ubigeo, prov.descripcion as 'Provincia',
       dis.cod_ubigeo, dis.descripcion as 'Distrito'
FROM Ubigeo AS dis
INNER JOIN Ubigeo AS prov ON dis.cod_ubigeo_sup = prov.cod_ubigeo
INNER JOIN Ubigeo AS dep ON prov.cod_ubigeo_sup = dep.cod_ubigeo 
WHERE dep.descripcion = 'TACNA';

