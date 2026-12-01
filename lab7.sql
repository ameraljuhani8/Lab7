CREATE TABLE [dbo].[book] (
    [Id]           INT          IDENTITY (1, 1) NOT NULL,
    [title]        VARCHAR (50) NULL,
    [info]         VARCHAR (50) NULL,
    [price]        INT          NULL,
    [discount]     VARCHAR (50) NULL,
    [pubdate]      DATE         NULL,
    [category]     INT          NULL,
    [bookquantity] INT          NULL,
    [imgfile]      VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[usersaccounts] (
    [Id]   INT          IDENTITY (1, 1) NOT NULL,
    [name] VARCHAR (50) NULL,
    [pass] VARCHAR (50) NULL,
    [role] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[bookorder] (
    [Id]        INT          IDENTITY (1, 1) NOT NULL,
    [custname]  VARCHAR (50) NOT NULL,
    [orderdate] DATE         DEFAULT (getdate()) NOT NULL,
    [total]     INT          NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[orderline] (
    [Id]        INT            IDENTITY (1, 1) NOT NULL,
    [itemname]  VARCHAR (50)   NOT NULL,
    [itemquant] INT            NOT NULL,
    [itemprice] DECIMAL (5, 1) NULL,
    [orderid]   INT            NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[items] (
    [Id]          INT          IDENTITY (1, 1) NOT NULL,
    [title]       VARCHAR (50) NULL,
    [description] VARCHAR (50) NULL,
    [price]       INT          NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

INSERT INTO usersaccounts (name, pass, role) VALUES ('aiman', '1111', 'customer'), ('ali', '2222', 'customer'), ('emad', '3333', 'admin');
