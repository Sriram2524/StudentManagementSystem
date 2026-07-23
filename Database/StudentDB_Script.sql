CREATE TABLE Students (
    RollNo INT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Course VARCHAR(50) NOT NULL,
    Marks INT NOT NULL
);

INSERT INTO Students (RollNo, Name, Course, Marks) VALUES (101, 'Rahul', 'BCA', 85);
INSERT INTO Students (RollNo, Name, Course, Marks) VALUES (102, 'Anjali', 'BCA', 90);