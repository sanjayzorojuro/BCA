set serveroutput on

declare

cursor emp_cursor is select empno,empname,basic from emp;
da number;
hra number;
pf number;
pt number;
gross number;
net number;


begin

for emp_rec in emp_cursor
loop
calculate_pay(emp_rec.basic,da,hra,pf,pt,gross,net);

dbms_output.put_line('...........................');
dbms_output.put_line('empno:'||emp_rec.empno||'empname:'||emp_rec.empname);
dbms_output.put_line('emp basic:'||emp_rec.basic||'da:'||da);
dbms_output.put_line('hra:'||hra||'pf:'||pf||'pt:'||pt);
dbms_output.put_line('gross:'||gross||'net:'||net);
dbms_output.put_line('...........................');
dbms_output.put_line(' ');

end loop;

end;
/