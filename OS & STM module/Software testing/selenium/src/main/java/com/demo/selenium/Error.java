package com.demo.selenium;

import org.openqa.selenium.By;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.chrome.ChromeDriver;

public class Error {

	public static void main(String[] args) {
		WebDriver driver =new ChromeDriver();
		driver.get("https://www.saucedemo.com/");
		driver.findElement(By.xpath("//*[@id=\"user-name\"]")).sendKeys("standard_use");
		driver.findElement(By.id("password")).sendKeys("secret_sauce");
		
		driver.findElement(By.name("login-button")).submit();
//		driver.findElement(By.className("submit-button btn_action")).submit();
		System.out.println(driver.findElement(By.xpath("//*[@id=\"login_button_container\"]/div/form/div[3]/h3")).getText());
		
//	  driver.findElement(By.xpath("//*[@id=\"login_button_container\"]/div/form/div[3]/h3")).getText();
		String s = "Epic sadface: Username and password do not match any user in this service";
		String s1 = driver.findElement(By.xpath("//*[@id=\"login_button_container\"]/div/form/div[3]/h3")).getText();
		if(s.equals(s1))
		{
			System.out.println("p");	
		}else {
			System.out.println("F");
		}
	}
	//*[@id="login-button"]
}//*[@id="login_button_container"]/div/form/div[3]
