package com.demo.service;

import java.util.List;

import com.demo.model.Employee;

public interface EmployeeSerInter {
	void addEmployee();
    void displayEmployee();
    Employee searchById(int id);
    Employee searchByName(String name);
    Employee modifyEmployee(int id);
    Employee deleteEmployee(int id);
    void displayEmployeeByDept(String dept);
    void saveEmployeesToFile();
    void getEmployeeFromFile();
}
