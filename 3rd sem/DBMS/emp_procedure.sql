create or replace procedure calculate_pay(
basic emp.basic%type,
da out number,
hra out number,
pf out number,
pt out number,
gross out number,
net out number)as

begin

if basic<=20000 then
  da:=basic*0.35;
  hra:=basic*0.08;
elsif basic>20000 and basic<=30000 then
  da:=basic*0.38;
  hra:=basic*0.09;
elsif basic>30000 and basic<=40000 then
  da:=basic*0.40;
  hra:=basic*0.10;
else
  da:=basic*0.48;
  hra:=basic*0.10;

end if;

gross:=basic+da+hra;

if gross*0.12<2000 then

  pf:=gross*0.12;
else
   pf:=2000;

end if;

if gross<25000 then
  pt:=100;
else
  pt:=200;
end if;

net:=gross-(pf+pt);

end;

/

