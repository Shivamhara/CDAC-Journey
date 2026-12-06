package com.demo.Employeedao;

import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.Scanner;
import java.io.*;
import com.demo.model.Employee;

public class EmployeeDaoImpl implements EmployeeDao{
     
	static List<Employee> employeeList = new ArrayList<Employee>();
	public File f;
	public EmployeeDaoImpl() {
		    f = new File("EmployeeData.txt");
			employeeList.add(new Employee(101, "Rahul Sharma", "9876543210",
		            "rahul.sharma@gmail.com", "IT", "Software Developer", 65000));

			employeeList.add(new Employee(102, "Priya Patil", "9876543211",
		            "priya.patil@gmail.com", "HR", "HR Manager", 75000));

			employeeList.add(new Employee(103, "Amit Kulkarni", "9876543212",
		            "amit.kulkarni@gmail.com", "Finance", "Accountant", 55000));

			employeeList.add(new Employee(104, "Sneha Joshi", "9876543213",
		            "sneha.joshi@gmail.com", "IT", "Senior Developer", 85000));

			employeeList.add(new Employee(105, "Vikas Deshmukh", "9876543214",
		            "vikas.deshmukh@gmail.com", "Sales", "Sales Executive", 45000));

	}
	@Override
	public void addEmployee(Employee emp) {
	    
	    employeeList.add(emp);

	    System.out.println("Employee added successfully!");
	}

	@Override
	public List<Employee> displayEmployee() {
		return employeeList;
	}

	@Override
	public Employee searchById(int id) {
		for(Employee e : employeeList) {
			if(e.getId() == id){
				return e;
			}
		}
		return null;
	}

	@Override
	public Employee searchByName(String name) {
		for(Employee e : employeeList) {
			if(e.getName().equals(name)) {
				return e;
			}
		}
		return null;
	}

	@Override
	public Employee modifyEmployee(int id) {
		for(Employee e: employeeList) {
			if(e.getId() == id) {
				// update email
				Scanner sc = new Scanner(System.in);
				System.out.println("Enter new email");
				String email = sc.nextLine();
				e.setEmail(email);
				System.out.println("Employee updated.");
				return e;
			}
		}
		return null;
	}

	@Override
	public Employee deleteEmployee(int id) {
		Iterator<Employee> it = employeeList.iterator();
        for(Employee e:employeeList) {
        	if(e.getId() == id) {
        		employeeList.remove(e);
        		return e;
        	}
        }
		return null;
	}

	@Override
	public List<Employee> displayEmployeeByDept(String dept) {
		List<Employee> employeeDept =  employeeList.stream().
				filter(e -> e.getDepartment().equals(dept)).toList();
		return employeeDept;
	}

	@Override
	public void saveEmployeesToFile() {	
		try {
			FileOutputStream fos = new FileOutputStream(f);
			ObjectOutputStream oos =  new ObjectOutputStream(fos);
			for(Employee e : employeeList) {
				oos.writeObject(e);
			}
			System.out.println("Employee data saved.");
		} catch (FileNotFoundException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
	}

	@Override
	public List<Employee> getEmployeeFromFile() {
		List<Employee> empDataFromFile = new ArrayList<Employee>();
		try {
			FileInputStream fis = new FileInputStream(f);
			ObjectInputStream ois = new ObjectInputStream(fis);
			try {
				while(true) {
						Employee e = (Employee)ois.readObject();
						empDataFromFile.add(e);
					
				}
			} catch (ClassNotFoundException e) {
				e.printStackTrace();
			}
		} catch (FileNotFoundException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
		
		return empDataFromFile;
	}

}
