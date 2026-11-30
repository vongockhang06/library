---------------------- PUBLISHERS ----------------------
INSERT INTO Publishers (publisher_name)
VALUES
('Pearson'),
('O''Reilly Media'),
('McGraw-Hill'),
('Wiley');

---------------------- CATEGORIES ----------------------
INSERT INTO Categories (category_name)
VALUES
('Computer Science'),
('Database'),
('Artificial Intelligence'),
('Programming'),
('Networking'),
('Mathematics');

---------------------- AUTHORS ----------------------
INSERT INTO Authors (author_name)
VALUES
('Thomas H. Cormen'),
('Robert C. Martin'),
('Martin Kleppmann'),
('Andrew S. Tanenbaum'),
('Ian Goodfellow'),
('Abraham Silberschatz'),
('Donald E. Knuth');

---------------------- BOOKS ----------------------
INSERT INTO Books (
    isbn,
    title,
    languages,
    edition,
    published_date,
    descriptions,
    cover_image
)
VALUES
('9780262046305', 'Introduction to Algorithms',
 'English', 4, '2022-04-05',
 'A comprehensive introduction to algorithms.',
 'https://example.com/covers/book1.jpg'),

('9780132350884', 'Clean Code',
 'English', 1, '2008-08-01',
 'A handbook of agile software craftsmanship.',
 'https://example.com/covers/book2.jpg'),

('9781491903995', 'Designing Data-Intensive Applications',
 'English', 1, '2017-03-16',
 'A guide to reliable, scalable, and maintainable systems.',
 'https://example.com/covers/book3.jpg'),

('9780132126953', 'Computer Networks',
 'English', 5, '2010-07-01',
 'Fundamentals of computer networking.',
 'https://example.com/covers/book4.jpg'),

('9780262035613', 'Deep Learning',
 'English', 1, '2016-11-18',
 'An introduction to modern deep learning.',
 'https://example.com/covers/book5.jpg'),

('9780073523323', 'Database System Concepts',
 'English', 6, '2010-03-01',
 'Fundamental concepts of database systems.',
 'https://example.com/covers/book6.jpg'),

('9787111641240', 'Python Programming Basics',
 'Chinese', 2, '2021-06-15',
 'A practical introduction to Python programming.',
 'https://example.com/covers/book7.jpg'),

('9787115583722', 'Data Structures and Algorithms',
 'Chinese', 3, '2023-01-10',
 'An introduction to data structures and algorithms.',
 'https://example.com/covers/book8.jpg');

 ---------------------- BOOK - PUBLISHER ----------------------
INSERT INTO Associate_Book_Publisher
    (book_id, publisher_id)
VALUES
(1, 1),
(2, 1),
(3, 2),
(4, 1),
(5, 3),
(6, 3),
(7, 1),
(8, 1);

---------------------- BOOK - CATEGORY ----------------------
INSERT INTO Associate_Book_Category
    (book_id, category_id)
VALUES
(1, 1),
(1, 4),
(2, 4),
(2, 1),
(3, 2),
(3, 1),
(4, 5),
(4, 1),
(5, 3),
(5, 6),
(6, 2),
(6, 1),
(7, 4),
(8, 1),
(8, 6);

---------------------- BOOK - AUTHOR ----------------------
INSERT INTO Associate_Book_Author
    (book_id, author_id)
VALUES
(1, 1),
(1, 7),
(2, 2),
(3, 3),
(4, 4),
(5, 5),
(6, 6),
(7, 2),
(8, 1);

---------------------- ROLES ----------------------
INSERT INTO Roles (role_name)
VALUES
('Admin'),
('Librarian'),
('Member');

---------------------- POLICIES ----------------------
INSERT INTO Policies (
    role_id,
    loan_days,
    max_loans,
    max_renewals,
    fine_per_day,
    reservation_hold_days
)
VALUES
(1, 30, 20, 5, 0.00, 14),
(2, 21, 15, 3, 0.00, 10),
(3, 14, 5, 2, 2.00, 7);

---------------------- USERS ----------------------
INSERT INTO Users (
    user_name,
    password_hash,
    name,
    phone,
    email,
    role_id,
    stat
)
VALUES
('admin01',
 'AQAAAAIAAYagAAAAEDC1pY+BuvtoFqHWC+uk5FVb1wrQLO4AGCnBYJ7dVUP/tjRCRE8KdXxUA2Z4LZ9qMw==',----DemoAdmin123
 'System Administrator', '0911000001',
 'admin01@example.com', 1, 'Active'),

('librarian01',
 'AQAAAAIAAYagAAAAEN0GCKY8NS7XtgIDDba9ah2z75Q9MN2haNd7YCmqF8o50A5mzyeV95S3w4Oe402V5g==',---DemoLibrarian123
 'John Librarian', '0911000002',
 'librarian01@example.com', 2, 'Active'),

('member01',
 'AQAAAAIAAYagAAAAEDC1pY+BuvtoFqHWC+uk5FVb1wrQLO4AGCnBYJ7dVUP/tjRCRE8KdXxUA2Z4LZ9qMw==',---DemoMember123
 'Alice Chen', '0911000003',
 'alice@example.com', 3, 'Active'),

('member02',
 'AQAAAAIAAYagAAAAEDC1pY+BuvtoFqHWC+uk5FVb1wrQLO4AGCnBYJ7dVUP/tjRCRE8KdXxUA2Z4LZ9qMw==',---DemoMember123
 'Bob Wang', '0911000004',
 'bob@example.com', 3, 'Active'),

('member03',
 'AQAAAAIAAYagAAAAEDC1pY+BuvtoFqHWC+uk5FVb1wrQLO4AGCnBYJ7dVUP/tjRCRE8KdXxUA2Z4LZ9qMw==',---DemoMember123
 'Charlie Lin', '0911000005',
 'charlie@example.com', 3, 'Active'),

('member04',
 'AQAAAAIAAYagAAAAEDC1pY+BuvtoFqHWC+uk5FVb1wrQLO4AGCnBYJ7dVUP/tjRCRE8KdXxUA2Z4LZ9qMw==',---DemoMember123
 'David Huang', '0911000006',
 'david@example.com', 3, 'Active'),

('member05',
 'AQAAAAIAAYagAAAAEDC1pY+BuvtoFqHWC+uk5FVb1wrQLO4AGCnBYJ7dVUP/tjRCRE8KdXxUA2Z4LZ9qMw==',---DemoMember123
 'Eva Liu', '0911000007',
 'eva@example.com', 3, 'Suspend'),

('member06',
 'AQAAAAIAAYagAAAAEDC1pY+BuvtoFqHWC+uk5FVb1wrQLO4AGCnBYJ7dVUP/tjRCRE8KdXxUA2Z4LZ9qMw==',---DemoMember123
 'Frank Wu', '0911000008',
 'frank@example.com', 3, 'Active');

 ---------------------- BOOK COPIES ----------------------
INSERT INTO BookCopies (
    book_id,
    shelf_location,
    copy_condition,
    stat
)
VALUES
-- Book 1
(1, 'A-01-01', 'Good', 'Borrowed'),
(1, 'A-01-02', 'Good', 'Borrowed'),
(1, 'A-01-03', 'Fair', 'Available'),

-- Book 2
(2, 'A-02-01', 'Good', 'Available'),
(2, 'A-02-02', 'Good', 'Borrowed'),

-- Book 3
(3, 'B-01-01', 'Good', 'Reserved'),
(3, 'B-01-02', 'Good', 'Available'),

-- Book 4
(4, 'B-02-01', 'Fair', 'Available'),

-- Book 5
(5, 'C-01-01', 'Good', 'Available'),
(5, 'C-01-02', 'Poor', 'Available'),

-- Book 6
(6, 'C-02-01', 'Good', 'Available'),
(6, 'C-02-02', 'Damaged', 'Available'),

-- Book 7
(7, 'D-01-01', 'Good', 'Available'),
(7, 'D-01-02', 'Fair', 'Available'),

-- Book 8
(8, 'D-02-01', 'Good', 'Available'),
(8, 'D-02-02', 'Good', 'Available');

---------------------- LOANS ----------------------
INSERT INTO Loans (
    user_id,
    copy_id,
    renewal_count,
    borrowed_at,
    returned_at,
    due_at,
    processed_by
)
VALUES
-- Currently borrowed
(3, 1, 0,
 DATEADD(DAY, -5, SYSDATETIME()),
 NULL,
 DATEADD(DAY, 9, SYSDATETIME()),
 2),

(4, 2, 1,
 DATEADD(DAY, -10, SYSDATETIME()),
 NULL,
 DATEADD(DAY, 4, SYSDATETIME()),
 2),

(5, 5, 2,
 DATEADD(DAY, -18, SYSDATETIME()),
 NULL,
 DATEADD(DAY, -4, SYSDATETIME()),
 2),

-- Historical loans (already returned)
(3, 3, 0,
 DATEADD(DAY, -40, SYSDATETIME()),
 DATEADD(DAY, -25, SYSDATETIME()),
 DATEADD(DAY, -26, SYSDATETIME()),
 2),

(6, 4, 1,
 DATEADD(DAY, -60, SYSDATETIME()),
 DATEADD(DAY, -42, SYSDATETIME()),
 DATEADD(DAY, -46, SYSDATETIME()),
 2);
 ---------------------- RESERVATIONS ----------------------
INSERT INTO Reservations (
    user_id,
    book_id,
    fullfilled_copy_id,
    reserved_at,
    expires_at,
    stat
)
VALUES
-- Pending: waiting for an available copy
(4, 5, NULL,
 DATEADD(DAY, -1, SYSDATETIME()),
 DATEADD(DAY, 6, SYSDATETIME()),
 'PENDING'),

-- Ready: a physical copy has been assigned
(6, 3, 6,
 DATEADD(DAY, -2, SYSDATETIME()),
 DATEADD(DAY, 5, SYSDATETIME()),
 'READY'),

-- Fulfilled: reservation has been completed
(3, 1, 3,
 DATEADD(DAY, -30, SYSDATETIME()),
 DATEADD(DAY, -23, SYSDATETIME()),
 'FULFILLED'),

-- Cancelled
(5, 4, NULL,
 DATEADD(DAY, -10, SYSDATETIME()),
 DATEADD(DAY, -3, SYSDATETIME()),
 'CANCELLED'),

-- Expired
(8, 2, NULL,
 DATEADD(DAY, -20, SYSDATETIME()),
 DATEADD(DAY, -13, SYSDATETIME()),
 'EXPIRED'),

-- Rejected
(7, 5, NULL,
 DATEADD(DAY, -15, SYSDATETIME()),
 DATEADD(DAY, -8, SYSDATETIME()),
 'REJECTED');