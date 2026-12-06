package com.demo.Employeedao;
import com.demo.model.*;
import java.util.*;




//7. Display Employees by Department 
//8. Save Employees to File 
//9. Read Employees from File 
public interface EmployeeDao {
	void addEmployee(Employee emp);
    List<Employee> displayEmployee();
    Employee searchById(int id);
    Employee searchByName(String name);
    Employee modifyEmployee(int id);
    Employee deleteEmployee(int id);
    List<Employee> displayEmployeeByDept(String dept);
    void saveEmployeesToFile();
    List<Employee> getEmployeeFromFile();
}
