set serveroutput on

declare

 ac_no bank.acno%type:='&acc_no';
amount bank.balance%type:='&amount';
bal bank.balance%type;
CHKIB varchar2(7);

begin

    CHKIB:='b_key';
    select balance into bal from bank where acno=ac_no;

     if(amount>100 and  amount<20000) then

         if (bal-amount>100) then

          execute immediate 'alter table bank disable constraint ' ||CHKIB;

          update bank set balance= bal-amount where acno=ac_no;

          execute immediate 'alter table bank enable novalidate constraint ' ||CHKIB;

        dbms_output.put_line('amount debited');
     else
        dbms_output.put_line('no sufficient balance');

     end if;
     else

        dbms_output.put_line('the amount should be less than or greater than 20000');

     end if;

    exception

         when no_data_found  then

              dbms_output.put_line('the account number entered is not found in the table');
  end;
/
