CREATE TABLE Role 
(
	RoleId int Primary Key IDENTITY(1,1),
	RoleName varchar(50) UNIQUE NOT NULL
);

CREATE TABLE Employee
(	
	EmpId int Primary Key IDENTITY(1,1),
	FName varchar(30) NOT NULL,
	LName varchar(30) NOT NULL,
	Email varchar(50) UNIQUE,
	PassHashed varchar(100) NOT NULL,
	IsActive BIT,
	RoleId int FOREIGN KEY REFERENCES Role(RoleId)
);

CREATE TABLE Promotion
(
	PromoId int primary key IDENTITY(1,1),
	PromoCode varchar(50) NOT NULL UNIQUE,
	DisValue DECIMAL (6,2) NOT NULL,
	Description varchar(200),
	StartDate Date NOT NULL,
	EndDate Date NOT NULL,
	IsActive BIT
);

CREATE TABLE Customer
(
	CustId int primary key IDENTITY(1,1),
	Email varchar(100) NOT NULL UNIQUE,
	PassHashed varchar(100) NOT NULL,
	CompanyName varchar(100),
	ContactPerson VARCHAR(100), 
	PhoneNum varchar(50) NOT NULL UNIQUE,
	CreditScore int Default 0
);

CREATE TABLE CustAddress
(
	AddressId int primary key IDENTITY(1,1),
	CustId int NOT NULL FOREIGN KEY REFERENCES Customer(CustId),
	Building varchar(20) ,
	Street Varchar(100) NOT NULL,
	City Varchar(50) NOT NULL
);
CREATE TABLE RentalOrder
(	
	OrderId int primary key IDENTITY(1,1),
	EmpId int FOREIGN KEY REFERENCES Employee(EmpId),
	OrderDate DATETIME2 NOT NULL default GETDATE(),
	RequiredDate Date NOT NULL,
	PromoId int FOREIGN KEY REFERENCES Promotion(PromoId),
	TotalAmount DECIMAL (10,2) NOT NULL,
	CustId int NOT NULL FOREIGN KEY REFERENCES Customer(CustId),
	OrderStatus varchar(50) NOT NULL,
	PaymentStatus varchar(50) NOT NULL,
	AddressId int NOT NULL FOREIGN KEY REFERENCES CustAddress(AddressId)
);

CREATE TABLE Category
(
	CategoryId int primary key IDENTITY(1,1),
	BaseDailyRate Decimal(10,2) NOT NULL,
	CategoryName varchar(50) UNIQUE NOT NULL
);
CREATE TABLE Equipment
(
	EquipId int primary key IDENTITY(1,1),
	SerialNumber VARCHAR(50) NOT NULL UNIQUE,
	Description varchar(200) NOT NULL,
	ModelName varchar(100) NOT NULL,
	PurchaseDate date NOT NULL,
	Condition varchar(50) NOT NULL,
	CurrentStatus varchar(50) NOT NULL,
	CategoryId int FOREIGN KEY REFERENCES Category(CategoryId)
);
CREATE TABLE RentalOrderDetails -- The Only Week Entity
(
	OrderId int ,
	EquipId int ,
	ReturnDate Date NOT NULL,
	AppliedDailyRate DECIMAL(10,2),
	PRIMARY KEY(OrderId,EquipId),
	FOREIGN KEY (OrderId) References RentalOrder(OrderId),
	FOREIGN KEY (EquipId) References Equipment(EquipId)

);
CREATE TABLE MaintenanceLog
(
	LogId int primary key IDENTITY(1,1),
	IssueDescription varchar(200) NOT NULL,
	LogDate DATE NOT NULL DEFAULT GETdate(),
	COST DECIMAL (6,2) NOT NULL,
	EquipId int FOREIGN KEY REFERENCES Equipment(EquipId),
	EmpId int FOREIGN KEY REFERENCES Employee(EmpId),
	Status varchar(50) NOT NULL
);
