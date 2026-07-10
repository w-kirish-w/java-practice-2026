create table account (
                         id serial unique not null,
                         first_name char(20) not null,
                         last_name char(20) not null,
                         age integer check(age > -1 and age < 181),
                         is_active boolean
);
insert into account (first_name, last_name, age) values ('Marsel', 'Sidikov', 32);
insert into account (first_name, last_name, age) values ('Kira', 'Kopytova', 18);
insert into account (first_name, last_name, age) values ('Kto', 'Kryche', 999);
select * from account;
drop table account;
