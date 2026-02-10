CREATE TABLE [dbo].[Person] (
	[Id] bigint NOT NULL IDENTITY,
	[First_Name] VARCHAR(80) NOT NULL,
	[Last_Name] VARCHAR(80) NOT NULL,
	[address] VARCHAR(80) NOT NULL,
	[gender] VARCHAR(80) NOT NULL,
	PRIMARY KEY ([Id])
);