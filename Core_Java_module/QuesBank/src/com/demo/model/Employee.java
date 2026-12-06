package com.demo.model;

import java.io.Serializable;

public class Employee implements Serializable{
	private int id;
	private String name, mobileNo, email, department, designation;
	private double salary;
	
	public Employee(int id, String name, String mobileNo, String email, String department, String designation,
			double salary) {
		this.id = id;
		this.name = name;
		this.mobileNo = mobileNo;
		this.email = email;
		this.department = department;
		this.designation = designation;
		this.salary = salary;
	}
	public Employee() { }
	
	@Override
	public String toString() {
		return "Employee [id=" + id + ", name=" + name + ", mobileNo=" + mobileNo + ", email=" + email + ", department="
				+ department + ", designation=" + designation + ", salary=" + salary + "]";
	}
	
	public int getId() {
		return id;
	}
	public void setId(int id) {
		this.id = id;
	}
	
	public String getName() {
		return name;
	}
	public void setName(String name) {
		this.name = name;
	}
	
	public String getMobileNo() {
		return mobileNo;
	}
	public void setMobileNo(String mobileNo) {
		this.mobileNo = mobileNo;
	}
	
	public String getEmail() {
		return email;
	}
	public void setEmail(String email) {
		this.email = email;
	}
	
	public String getDepartment() {
		return department;
	}
	public void setDepartment(String department) {
		this.department = department;
	}
	
	public String getDesignation() {
		return designation;
	}
	public void setDesignation(String designation) {
		this.designation = designation;
	}
	
	public double getSalary() {
		return salary;
	}	
	public void setSalary(double salary) {
		this.salary = salary;
	}

	
}
