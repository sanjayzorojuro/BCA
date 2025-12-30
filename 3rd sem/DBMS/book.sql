set serveroutput on

declare

cursor book_cursor is select bcode,author,title,category,price from book;
cbcode book.bcode%type;
cauthor book.author%type;
ctitle book.title%type;
ccategory book.category%type;
cprice book.price%type;
selling_price number;
discount_amt number;
pnumber number;

begin

dbms_output.put_line('book_code||category||title||author||price||discount%discount_amt||selling_price');
dbms_output.put_line('................................');

open book_cursor;
loop
fetch book_cursor into cbcode,cauthor,ctitle,ccategory,cprice;
exit when book_cursor% notfound;

if upper(cbcode)='a' and upper(ccategory)='novels' then discount_amt:=round(cprice*0.10,2);
 pnumber:=10;
elsif upper(cbcode)='a' and upper(ccategory)='technology' then discount_amt:=round(cprice*0.125,2);
 pnumber:=12.5;
elsif upper(cbcode)='b' and upper(ccategory)='commerce' then discount_amt:=round(cprice*0.18,2);
 pnumber:=18;
elsif upper(cbcode)='b' and upper(ccategory)='science' then discount_amt:=round(cprice*0.19,2);
 pnumber:=19;
elsif upper (cbcode)='c' and upper (ccategory)='songs' then discount_amt:=round(cprice*0.25,2);
 pnumber:=25;
elsif upper (cbcode)='c' and upper(ccategory)='sports' then discount_amt:=round(cprice*0.24,2);
 pnumber:=24;
elsif upper (cbcode)='d' then discount_amt:=round(cprice*0.28,2);
 pnumber:=28;
end if;

selling_price:=round(cprice-discount_amt,2);
dbms_output.put_line(rpad(cbcode,10)||'|'||rpad(ccategory,12)||'|'||rpad(ctitle,14)||'|'||rpad(cauthor,13)||'|'||rpad(cprice,8)||'|'||rpad(pnumber,11)||'|'||rpad(selling_price,16)||'|'||rpad(discount_amt,10));
                    
end loop;
close book_cursor;

exception
 
 when others then
            dbms_output.put_line('error:'||sqlerrm);

  close book_cursor;

end;
/
