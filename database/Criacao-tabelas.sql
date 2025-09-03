create database bd_musica;
use bd_musica;

create table cantor(
cd_cantor int primary key auto_increment,
nm_cantor varchar(45) not null
);

create table album(
cd_album int primary key auto_increment,
nm_album varchar(45) not null,
ano_lancamento year not null,
fk_cd_cantor int,
foreign key(fk_cd_cantor) references cantor(cd_cantor)
);

create table musica(
cd_musica int primary key auto_increment,
nm_musica varchar(45) not null,
fk_cd_album int,
foreign key (fk_cd_album) references album (cd_album)
);