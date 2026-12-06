package com.demo.presentation;
import java.util.*;
import com.demo.service.*;
import com.demo.model.Employee;
public class TestEmployeeList {

	public static void main(String[] args) {
		Scanner sc = new Scanner(System.in);
		EmployeeService es = new EmployeeService();
		int ch;
		do {
			System.out.println("1. Add Employee");
			System.out.println("2. Display all Employee");
			System.out.println("3. Search Employee by ID");
			System.out.println("4. Search Employee by Name");
			System.out.println("5. Modify Employee by ID");
			System.out.println("6. Delete Employee");
			System.out.println("7. Display Employee by department");
			System.out.println("8. Save Employees to File");
			System.out.println("9. Read Employees from File ");
			System.out.println("10. Exit");
			
			System.out.print("Enter your choice: ");
			ch = sc.nextInt();
			sc.nextLine();
			switch(ch) {
				case 1 ->{
					es.addEmployee();
				}
				case 2 ->{
					es.displayEmployee();
				}
				case 3->{
					System.out.print("Enter id to search:");
					int id = sc.nextInt();
					Employee e = es.searchById(id);
					System.out.println("Employee Found : "+ e);
				}
				case 4->{
					System.out.print("Enter name to search:");
					String name = sc.nextLine();
					Employee e = es.searchByName(name);
					System.out.println("Employee Found : "+ e);
				}
				case 5->{
					System.out.print("Enter id to modify:");
					int id = sc.nextInt();
					Employee e = es.modifyEmployee(id);
					System.out.println("Employee Modified : "+ e);
				}
                case 6 ->{
                	System.out.print("Enter id to delete:");
					int id = sc.nextInt();
					Employee e = es.deleteEmployee(id);
					System.out.println("Employee Deleted : "+ e);
				}
				case 7 ->{
					System.out.println("Enter Department");
					String dept = sc.nextLine();
					es.displayEmployeeByDept(dept);
				}
				case 8->{
					es.saveEmployeesToFile();
				}
				case 9->{
					es.getEmployeeFromFile();
				}
				case 10->{
					System.out.println("Exiting...");
					break;	
				}
				default->{
					System.out.println("Enter valid choice.");
				}
			}
		}while(ch !=0);
	
	}

}
