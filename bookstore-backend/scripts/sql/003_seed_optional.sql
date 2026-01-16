-- 003_seed_optional.sql

BEGIN
  INSERT INTO Canal_Compra (Nome) VALUES ('Balcao');
  INSERT INTO Canal_Compra (Nome) VALUES ('Self-service');
  INSERT INTO Canal_Compra (Nome) VALUES ('Internet');
  INSERT INTO Canal_Compra (Nome) VALUES ('Evento');
  COMMIT;
EXCEPTION WHEN DUP_VAL_ON_INDEX THEN
  NULL;
END;
/
