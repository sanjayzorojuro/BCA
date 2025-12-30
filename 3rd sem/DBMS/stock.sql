set serveroutput on

declare

p_no stock.pno%type;
curr_qty stock.qty_avail%type;
qty varchar2(10);
result varchar2(10);
low_stock exception;


begin
  
  p_no:='&pno';
  qty:='&qty';

  select qty_avail into curr_qty from stock where pno=p_no;

  if(curr_qty<qty) then
   
      raise low_stock;
  else
    
     update stock set qty_avail=curr_qty-qty where pno=p_no;

     result:='success';
  end if;

  dbms_output.put_line(result);

 exception
  
    when low_stock then
   
    dbms_output.put_line('no sufficient stock available');

    when no_data_found then

    dbms_output.put_line('no such produvt found in the table');
end;
/
    
 