package com.demo.service;

import java.util.List;
import java.util.Scanner;

import com.demo.model.Employee;
import com.demo.Employeedao.*;

public class EmployeeService implements EmployeeSerInter{
	private EmployeeDao edi;
	
	public EmployeeService() {
		this.edi  = new EmployeeDaoImpl();
	}
    @Override
	public void addEmployee() {Scanner sc = new Scanner(System.in);

    System.out.print("Enter Employee ID: ");
    int id = sc.nextInt();
    sc.nextLine(); // consume newline

    System.out.print("Enter Name: ");
    String name = sc.nextLine();

    System.out.print("Enter Mobile Number: ");
    String mobileNo = sc.nextLine();

    System.out.print("Enter Email: ");
    String email = sc.nextLine();

    System.out.print("Enter Department: ");
    String department = sc.nextLine();

    System.out.print("Enter Designation: ");
    String designation = sc.nextLine();

    System.out.print("Enter Salary: ");
    double salary = sc.nextDouble();

    Employee emp = new Employee(id, name, mobileNo, email, department, designation, salary);

		edi.addEmployee(emp);	
	}

	@Override
	public void displayEmployee() {
		List<Employee> emps = edi.displayEmployee();
		for(Employee e :emps) {
			System.out.println(e);
		}

	}

	@Override
	public Employee searchById(int id) {
		Employee e = edi.searchById(id);
		return e;
	}

	@Override
	public Employee searchByName(String name) {
		Employee e = edi.searchByName(name);
		return e;
	}

	@Override
	public Employee modifyEmployee(int id) {
		Employee e = edi.modifyEmployee(id);
		return e;
	}

	@Override
	public Employee deleteEmployee(int id) {
		// TODO Auto-generated method stub
		Employee e = edi.deleteEmployee(id);
		return e;
	}

	@Override
	public void displayEmployeeByDept(String dept) {
		List<Employee> employeeDept = edi.displayEmployeeByDept(dept);	
	    for(Employee e: employeeDept) {
	    	System.out.println(e);
	    }
	}

	@Override
	public void saveEmployeesToFile() {
		edi.saveEmployeesToFile();
	}

	@Override
	public void getEmployeeFromFile() {
		List<Employee> emps = edi.getEmployeeFromFile();
		for(Employee e:emps) {
			System.out.println(e);
		}
		
	}

}
