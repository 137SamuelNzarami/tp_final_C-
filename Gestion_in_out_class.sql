create database gestion_in_out
create table cour(id int identity(1,1),jour varchar(50) not null PRIMARY KEY, date_jour date, examen varchar(30))

create table promotion(promotion varchar(15) not null)

create table etudiant(promotion varchar(15) not null,mat varchar(10),nom varchar(60))
select nom from etudiant where mat=4622
create table liste_etudiant_entree(id int identity(1,1) primary key,mat varchar(15) not null,noms varchar(60),heure_entree time, date_jour date,examen varchar(30),jour_cour varchar(50),promotion varchar(15),
        FOREIGN KEY (jour_cour) REFERENCES cour(jour))
select * from liste_etudiant_entree
SELECT id,jour,examen,date_jour FROM cour ORDER BY jour ASC

create table liste_etudiant_sorti(id int identity(1,1) primary key,mat varchar(15) not null,noms varchar(60),heure_entree time, date_jour date,examen varchar(30),jour_cour varchar(50),promotion varchar(15),heure_sortie time,
        FOREIGN KEY (jour_cour) REFERENCES cour(jour))

select * from etudiant where promotion='L2/S.I'
delete from cour where id=3
