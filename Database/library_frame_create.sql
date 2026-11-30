DROP TABLE IF EXISTS Reservations;
DROP TABLE IF EXISTS Loans;
DROP TABLE IF EXISTS BookCopies;
DROP TABLE IF EXISTS Associate_Book_Publisher;
DROP TABLE IF EXISTS Associate_Book_Category;
DROP TABLE IF EXISTS Associate_Book_Author;
DROP TABLE IF EXISTS Books;
DROP TABLE IF EXISTS Publishers;
DROP TABLE IF EXISTS Categories;
DROP TABLE IF EXISTS Authors;
DROP TABLE IF EXISTS Policies;
DROP TABLE IF EXISTS Users;
DROP TABLE IF EXISTS Roles;
--- TEXT cannot be UNIQUE => Change to VARCHAR(255)
--- SQL Server does not have TIMESTAMPE type => Change to DATETIME2
-----------------------Book's extra info------------------------------
CREATE TABLE Publishers(
	publisher_id SMALLINT IDENTITY(1,1) PRIMARY KEY,
	publisher_name VARCHAR(50) NOT NULL
);

CREATE TABLE Categories(
	category_id SMALLINT IDENTITY(1,1) PRIMARY KEY,
	category_name VARCHAR(50) NOT NULL
);

CREATE TABLE Authors(
	author_id SMALLINT IDENTITY(1,1) PRIMARY KEY,
	author_name VARCHAR(50) NOT NULL
);

----------------------Book-------------------------------
CREATE TABLE Books(
	book_id INT IDENTITY(1,1) PRIMARY KEY,
	isbn CHAR(13) UNIQUE NOT NULL,
	title VARCHAR(100) NOT NULL,
	languages VARCHAR(20) NOT NULL DEFAULT 'Chinese',
	edition SMALLINT NOT NULL,
	published_date DATE,
	descriptions VARCHAR(255),
	cover_image VARCHAR(255) UNIQUE,
	CONSTRAINT lang_enum CHECK (languages IN ('Chinese','English'))
);

----------------------Associate table-------------------------------
CREATE TABLE Associate_Book_Publisher(
	publisher_id SMALLINT,
	book_id INT,
	PRIMARY KEY (book_id, publisher_id),
	CONSTRAINT fk_pub_publisher FOREIGN KEY (publisher_id) REFERENCES Publishers(publisher_id),
	CONSTRAINT fk_pub_book FOREIGN KEY (book_id) REFERENCES Books(book_id)
);

CREATE TABLE Associate_Book_Category(
	category_id SMALLINT,
	book_id INT,
	PRIMARY KEY (book_id, category_id),
	CONSTRAINT fk_cat_category FOREIGN KEY (category_id) REFERENCES Categories(category_id),
	CONSTRAINT fk_cat_book FOREIGN KEY (book_id) REFERENCES Books(book_id)
);

CREATE TABLE Associate_Book_Author(
	author_id SMALLINT,
	book_id INT,
	PRIMARY KEY (book_id, author_id),
	CONSTRAINT fk_auth_author FOREIGN KEY (author_id) REFERENCES Authors(author_id),
	CONSTRAINT fk_auth_book FOREIGN KEY (book_id) REFERENCES Books(book_id)
);

---------------------User's extra info--------------------------------
CREATE TABLE Roles(
	role_id SMALLINT IDENTITY(1,1) PRIMARY KEY,
	role_name VARCHAR(50) NOT NULL
);

CREATE TABLE Policies(
	policy_id SMALLINT IDENTITY(1,1) PRIMARY KEY,
	role_id SMALLINT,
	loan_days SMALLINT NOT NULL,
	max_loans SMALLINT NOT NULL,
	max_renewals SMALLINT NOT NULL,
	fine_per_day DECIMAL(5,2) NOT NULL,
	reservation_hold_days SMALLINT NOT NULL,
	CONSTRAINT fk_policy_role FOREIGN KEY (role_id) REFERENCES Roles(role_id)
);

---------------------User--------------------------------
CREATE TABLE Users(
	user_id INT IDENTITY(1,1) PRIMARY KEY,
	user_name VARCHAR(30) NOT NULL UNIQUE,
	password_hash VARCHAR(255) NOT NULL,
	name VARCHAR(50) NOT NULL,
	phone VARCHAR(15) NOT NULL,
	email VARCHAR(100) NOT NULL,
	created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
	updated_at DATETIME2 NULL,
	stat VARCHAR(20) NOT NULL DEFAULT 'Active',
	role_id SMALLINT,
	CONSTRAINT update_time CHECK (updated_at IS NULL OR updated_at >= created_at),
	CONSTRAINT status_enum CHECK (stat IN ('Active','Suspend')),
	CONSTRAINT fk_user_role FOREIGN KEY (role_id) REFERENCES Roles(role_id)
);

----------------------Book Copy-------------------------------
CREATE TABLE BookCopies(
	copy_id INT IDENTITY(1,1) PRIMARY KEY,
	book_id INT,
	shelf_location VARCHAR(50) NOT NULL,
	copy_condition VARCHAR(20) NOT NULL DEFAULT 'Good',
	stat VARCHAR(20) NOT NULL DEFAULT 'Available',
	CONSTRAINT fk_bookcopy_book FOREIGN KEY (book_id) REFERENCES Books(book_id),
	CONSTRAINT copy_status_enum CHECK (stat IN ('Available','Borrowed','Reserved')),
	CONSTRAINT condition_enum CHECK (copy_condition IN ('Good','Fair','Poor','Damaged'))
);

------------------------Borrow/Loan-----------------------------
CREATE TABLE Loans(
	loan_id INT IDENTITY(1,1) PRIMARY KEY,
	user_id INT,
	copy_id INT,
	renewal_count SMALLINT NOT NULL DEFAULT 0,
	borrowed_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
	returned_at DATETIME2 NULL,
	due_at DATETIME2 NOT NULL,
	processed_by INT,
	CONSTRAINT fk_loan_user FOREIGN KEY (user_id) REFERENCES Users(user_id),
	CONSTRAINT fk_loan_copy FOREIGN KEY (copy_id) REFERENCES BookCopies(copy_id),
	CONSTRAINT fk_loan_librarian FOREIGN KEY (processed_by) REFERENCES Users(user_id)
);

------------------------Reservation-----------------------------
CREATE TABLE Reservations(
	reservation_id INT IDENTITY(1,1) PRIMARY KEY,
	user_id INT,
	book_id INT,
	fullfilled_copy_id INT,
	reserved_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
	expires_at DATETIME2 NOT NULL,
	stat VARCHAR(20) NOT NULL DEFAULT 'PENDING',
	CONSTRAINT fk_reservation_user FOREIGN KEY (user_id) REFERENCES Users(user_id),
	CONSTRAINT fk_reservation_copy FOREIGN KEY (fullfilled_copy_id) REFERENCES BookCopies(copy_id),
	CONSTRAINT fk_reservation_book FOREIGN KEY (book_id) REFERENCES Books(book_id),
	CONSTRAINT stat_enum CHECK(stat IN ('PENDING', 'READY', 'FULFILLED', 'CANCELLED', 'EXPIRED', 'REJECTED'))
);