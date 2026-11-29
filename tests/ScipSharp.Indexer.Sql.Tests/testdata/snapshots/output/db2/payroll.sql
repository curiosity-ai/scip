  --#SET TERMINATOR @
  -- Db2 for LUW: unquoted names fold to upper case; SQL PL with an @ terminator.
--⌄ enclosing_range_start scip-sql . db2 . PAYROLL/EMPLOYEE#
  CREATE TABLE payroll.employee (
--             ^^^^^^^ reference scip-sql . db2 . PAYROLL/
--                     ^^^^^^^^ definition scip-sql . db2 . PAYROLL/EMPLOYEE#
--                              kind Class
--                              display_name employee
--                              documentation
--                              > ```sql
--                              > TABLE PAYROLL.employee
--                              > ```
--                              documentation
--                              > #SET TERMINATOR @
--                              > Db2 for LUW: unquoted names fold to upper case; SQL PL with an @ terminator.
--  ⌄ enclosing_range_start scip-sql . db2 . PAYROLL/EMPLOYEE#EMPNO.
    empno CHAR(6) NOT NULL PRIMARY KEY,
--  ^^^^^ definition scip-sql . db2 . PAYROLL/EMPLOYEE#EMPNO.
--        kind Field
--        display_name empno
--        documentation
--        > ```sql
--        > empno CHAR(6) NOT NULL PRIMARY KEY
--        > ```
--                                   ⌃ enclosing_range_end scip-sql . db2 . PAYROLL/EMPLOYEE#EMPNO.
--  ⌄ enclosing_range_start scip-sql . db2 . PAYROLL/EMPLOYEE#LASTNAME.
    lastname VARCHAR(15) NOT NULL,
--  ^^^^^^^^ definition scip-sql . db2 . PAYROLL/EMPLOYEE#LASTNAME.
--           kind Field
--           display_name lastname
--           documentation
--           > ```sql
--           > lastname VARCHAR(15) NOT NULL
--           > ```
--                              ⌃ enclosing_range_end scip-sql . db2 . PAYROLL/EMPLOYEE#LASTNAME.
--  ⌄ enclosing_range_start scip-sql . db2 . PAYROLL/EMPLOYEE#SALARY.
    salary DECIMAL(9, 2),
--  ^^^^^^ definition scip-sql . db2 . PAYROLL/EMPLOYEE#SALARY.
--         kind Field
--         display_name salary
--         documentation
--         > ```sql
--         > salary DECIMAL(9, 2)
--         > ```
--                     ⌃ enclosing_range_end scip-sql . db2 . PAYROLL/EMPLOYEE#SALARY.
--  ⌄ enclosing_range_start scip-sql . db2 . PAYROLL/EMPLOYEE#SYS_START.
    sys_start TIMESTAMP(12) GENERATED ALWAYS AS ROW BEGIN IMPLICITLY HIDDEN,
--  ^^^^^^^^^ definition scip-sql . db2 . PAYROLL/EMPLOYEE#SYS_START.
--            kind Field
--            display_name sys_start
--            documentation
--            > ```sql
--            > sys_start TIMESTAMP(12) GENERATED ALWAYS AS ROW BEGIN IMPLICITLY HIDDEN
--            > ```
--                                                                        ⌃ enclosing_range_end scip-sql . db2 . PAYROLL/EMPLOYEE#SYS_START.
--  ⌄ enclosing_range_start scip-sql . db2 . PAYROLL/EMPLOYEE#SYS_END.
    sys_end TIMESTAMP(12) GENERATED ALWAYS AS ROW END IMPLICITLY HIDDEN,
--  ^^^^^^^ definition scip-sql . db2 . PAYROLL/EMPLOYEE#SYS_END.
--          kind Field
--          display_name sys_end
--          documentation
--          > ```sql
--          > sys_end TIMESTAMP(12) GENERATED ALWAYS AS ROW END IMPLICITLY HIDDEN
--          > ```
--                                                                    ⌃ enclosing_range_end scip-sql . db2 . PAYROLL/EMPLOYEE#SYS_END.
    PERIOD SYSTEM_TIME (sys_start, sys_end)
  ) ORGANIZE BY ROW@
--                ⌃ enclosing_range_end scip-sql . db2 . PAYROLL/EMPLOYEE#
  
--⌄ enclosing_range_start scip-sql . db2 . PAYROLL/EMP#
  CREATE ALIAS payroll.emp FOR TABLE payroll.employee@
--             ^^^^^^^ reference scip-sql . db2 . PAYROLL/
--                     ^^^ definition scip-sql . db2 . PAYROLL/EMP#
--                         kind TypeAlias
--                         display_name emp
--                         documentation
--                         > ```sql
--                         > SYNONYM PAYROLL.emp FOR payroll.employee
--                         > ```
--                         relationship scip-sql . db2 . PAYROLL/EMPLOYEE# reference
--                                   ^^^^^^^ reference scip-sql . db2 . PAYROLL/
--                                           ^^^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#
--                                                  ⌃ enclosing_range_end scip-sql . db2 . PAYROLL/EMP#
  
--⌄ enclosing_range_start scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).
  CREATE OR REPLACE PROCEDURE payroll.raise_all (IN pct DECIMAL(5, 2), OUT raised INTEGER)
--                            ^^^^^^^ reference scip-sql . db2 . PAYROLL/
--                                    ^^^^^^^^^ definition scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).
--                                              kind Method
--                                              display_name raise_all
--                                              documentation
--                                              > ```sql
--                                              > PROCEDURE PAYROLL.raise_all(IN pct DECIMAL(5, 2), OUT raised INTEGER)
--                                              > ```
--                                                  ^^^ definition scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).(PCT)
--                                                      kind Parameter
--                                                      display_name pct
--                                                      documentation
--                                                      > ```sql
--                                                      > IN pct DECIMAL(5, 2)
--                                                      > ```
--                                                                         ^^^^^^ definition scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).(RAISED)
--                                                                                kind Parameter
--                                                                                display_name raised
--                                                                                documentation
--                                                                                > ```sql
--                                                                                > OUT raised INTEGER
--                                                                                > ```
  LANGUAGE SQL
  SPECIFIC raise_all
  BEGIN
--          ⌄ enclosing_range_start local 0
    DECLARE v_empno CHAR(6);
--          ^^^^^^^ definition local 0
--                  kind Variable
--                  display_name v_empno
--                  documentation
--                  > ```sql
--                  > DECLARE v_empno CHAR(6)
--                  > ```
--                        ⌃ enclosing_range_end local 0
--          ⌄ enclosing_range_start local 1
    DECLARE at_end INTEGER DEFAULT 0;
--          ^^^^^^ definition local 1
--                 kind Variable
--                 display_name at_end
--                 documentation
--                 > ```sql
--                 > DECLARE at_end INTEGER
--                 > ```
--                                 ⌃ enclosing_range_end local 1
--          ⌄ enclosing_range_start local 2
    DECLARE c1 CURSOR WITH HOLD FOR SELECT empno FROM payroll.employee WHERE salary IS NOT NULL;
--          ^^ definition local 2
--             kind Variable
--             display_name c1
--             documentation
--             > ```sql
--             > DECLARE c1 CURSOR
--             > ```
--                                         ^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#EMPNO.
--                                                    ^^^^^^^ reference scip-sql . db2 . PAYROLL/
--                                                            ^^^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#
--                                                                           ^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#SALARY.
--                                                                                            ⌃ enclosing_range_end local 2
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET at_end = 1;
--                                             ^^^^^^ reference local 1
    SET raised = 0;
--      ^^^^^^ reference scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).(RAISED)
    OPEN c1;
--       ^^ reference local 2
    fetch_loop: LOOP
      FETCH c1 INTO v_empno;
--          ^^ reference local 2
--                  ^^^^^^^ reference local 0
      IF at_end = 1 THEN LEAVE fetch_loop; END IF;
--       ^^^^^^ reference local 1
      UPDATE payroll.employee SET salary = salary * (1 + pct / 100) WHERE empno = v_empno;
--           ^^^^^^^ reference scip-sql . db2 . PAYROLL/
--                   ^^^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#
--                                ^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#SALARY.
--                                         ^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#SALARY.
--                                                       ^^^ reference scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).(PCT)
--                                                                        ^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#EMPNO.
--                                                                                ^^^^^^^ reference local 0
      SET raised = raised + 1;
--        ^^^^^^ reference scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).(RAISED)
--                 ^^^^^^ reference scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).(RAISED)
    END LOOP;
    CLOSE c1;
--        ^^ reference local 2
  END@
--  ⌃ enclosing_range_end scip-sql . db2 . PAYROLL/RAISE_ALL(numeric).
  
  SELECT e.lastname, e.salary
--       ^ reference local 3
--         ^^^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#LASTNAME.
--                   ^ reference local 3
--                     ^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#SALARY.
  FROM payroll.emp e
--     ^^^^^^^ reference scip-sql . db2 . PAYROLL/
--             ^^^ reference scip-sql . db2 . PAYROLL/EMP#
--                 ^ definition local 3
--                   kind Variable
--                   display_name e
--                   documentation
--                   > ```sql
--                   > e: payroll.emp
--                   > ```
  ORDER BY e.salary DESC
--         ^ reference local 3
--           ^^^^^^ reference scip-sql . db2 . PAYROLL/EMPLOYEE#SALARY.
  FETCH FIRST 5 ROWS ONLY
  WITH UR@
  
  SELECT CURRENT TIMESTAMP FROM SYSIBM.SYSDUMMY1@
--                              ^^^^^^ reference scip-sql . db2 . SYSIBM/
--                                     ^^^^^^^^^ reference scip-sql . db2 . SYSIBM/SYSDUMMY1#
  
