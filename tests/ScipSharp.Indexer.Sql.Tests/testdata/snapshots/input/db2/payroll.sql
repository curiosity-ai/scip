--#SET TERMINATOR @
-- Db2 for LUW: unquoted names fold to upper case; SQL PL with an @ terminator.
CREATE TABLE payroll.employee (
  empno CHAR(6) NOT NULL PRIMARY KEY,
  lastname VARCHAR(15) NOT NULL,
  salary DECIMAL(9, 2),
  sys_start TIMESTAMP(12) GENERATED ALWAYS AS ROW BEGIN IMPLICITLY HIDDEN,
  sys_end TIMESTAMP(12) GENERATED ALWAYS AS ROW END IMPLICITLY HIDDEN,
  PERIOD SYSTEM_TIME (sys_start, sys_end)
) ORGANIZE BY ROW@

CREATE ALIAS payroll.emp FOR TABLE payroll.employee@

CREATE OR REPLACE PROCEDURE payroll.raise_all (IN pct DECIMAL(5, 2), OUT raised INTEGER)
LANGUAGE SQL
SPECIFIC raise_all
BEGIN
  DECLARE v_empno CHAR(6);
  DECLARE at_end INTEGER DEFAULT 0;
  DECLARE c1 CURSOR WITH HOLD FOR SELECT empno FROM payroll.employee WHERE salary IS NOT NULL;
  DECLARE CONTINUE HANDLER FOR NOT FOUND SET at_end = 1;
  SET raised = 0;
  OPEN c1;
  fetch_loop: LOOP
    FETCH c1 INTO v_empno;
    IF at_end = 1 THEN LEAVE fetch_loop; END IF;
    UPDATE payroll.employee SET salary = salary * (1 + pct / 100) WHERE empno = v_empno;
    SET raised = raised + 1;
  END LOOP;
  CLOSE c1;
END@

SELECT e.lastname, e.salary
FROM payroll.emp e
ORDER BY e.salary DESC
FETCH FIRST 5 ROWS ONLY
WITH UR@

SELECT CURRENT TIMESTAMP FROM SYSIBM.SYSDUMMY1@
