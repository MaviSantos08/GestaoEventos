/* 1. Ver seus usu?rios e seus ID?s */
select * from AspNetUsers
/*  - Id do usuário  Comum*/
/*  - Id do usuário  ADM*/

/* 2. Criar as Roles (Admin, Financeiro, User e etc) */
Insert Into AspNetRoles Values (NEWID(), 'Admin', 'Admin', NEWID())
Insert Into AspNetRoles Values (NEWID(), 'User', 'User', NEWID())

select * from AspNetRoles
/*- Id da Role ADM */
/* - Id da Role User */

/* 3. Vincula um usuário a uma posição */
Insert Into AspNetUserRoles (UserId, RoleId)
Values ('', '')

Insert Into AspNetUserRoles (UserId, RoleId)
Values ('', '')

select * from AspNetUserRoles
