/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package secure.code.prototype;

/**
 *
 * @author Zack
 */
import java.util.Scanner;
import java.util.Random;

public class SecureCodePrototype {

    /**
     * @param args the command line arguments
     */
    
    public static void main(String[] args) {
        // Generate a random 8-digit number
        Random random = new Random();
        int passcode = 10000000 + random.nextInt(90000000);
        
        try (Scanner scanner = new Scanner(System.in)) {
            int userType = 0;
            
            OUTER:
            while (true) {
                System.out.println("Enter 1 if you are a chef, 2 if you are a delivery person, or 3 to quit:");
                
                if (scanner.hasNextInt()) {
                    userType = scanner.nextInt();
                    if (userType == 1) {
                        while (true) {
                            System.out.println("Enter 1 to view the current rear door passcode or 2 to return to select if you are a chef or delivery person:");
                            if (scanner.hasNextInt()) {
                                int chefOption = scanner.nextInt();
                                if (chefOption == 1) {
                                    System.out.println("Rear door passcode: " + passcode);
                                } else if (chefOption == 2) {
                                    System.out.println("Returning to previous menu.");
                                    break;
                                } else {
                                    System.out.println("Invalid input. Please enter 1 or 2.");
                                }
                            } else {
                                System.out.println("Invalid input. Please enter a number.");
                                scanner.next(); // Clear the invalid input
                            }
                        }
                    } else if (userType == 2) {
                        while (true) {
                            System.out.println("Enter 1 to open the rear door or 2 to return to select if you are a chef or delivery person:");
                            if (scanner.hasNextInt()) {
                                int deliveryPersonOption = scanner.nextInt();
                                if (deliveryPersonOption == 1) {
                                    while (true) {
                                        System.out.println("Enter the rear door code:");
                                        if (scanner.hasNextInt()) {
                                            int deliveryPersonCodeAttempt = scanner.nextInt();
                                            if (deliveryPersonCodeAttempt == passcode) {
                                                System.out.println("Rear door opened.");
                                                while (true) {
                                                    System.out.println("Enter 1 to insert items or 2 to close the rear door:");
                                                    if (scanner.hasNextInt()) {
                                                        int rearDoorOption = scanner.nextInt();
                                                        if (rearDoorOption == 1) {
                                                            System.out.println("Inserting items...");
                                                        } else if (rearDoorOption == 2) {
                                                            System.out.println("Closing rear door, passcode has now been randomised.");
                                                            passcode = 10000000 + random.nextInt(90000000);
                                                            break;
                                                        } else {
                                                            System.out.println("Invalid input. Please enter 1 or 2.");
                                                            }
                                                    } else {
                                                        System.out.println("Invalid input. Please enter a number.");
                                                        scanner.next(); // Clear the invalid input
                                                    }
                                                }
                                                break;
                                            } else {
                                                System.out.println("Wrong passcode, the code has now been randomized.");
                                                passcode = 10000000 + random.nextInt(90000000);
                                                break;
                                            }
                                        } 
                                    }
                                } else if (deliveryPersonOption == 2) {
                                    System.out.println("Returning to previous menu.");
                                    break;
                                } else {
                                    System.out.println("Invalid input. Please enter 1 or 2.");
                                }
                            } else {
                                System.out.println("Invalid input. Please enter a number.");
                                scanner.next(); // Clear the invalid input
                            }
                        }
                    } else if (userType == 3) {
                        System.out.println("Exiting the program.");
                        break;
                    } else {
                        System.out.println("Invalid input. Please enter 1, 2, or 3.");
                    }
                } else {
                    System.out.println("Invalid input. Please enter a number.");
                    scanner.next(); // Clear the invalid input
                }
            }
            
        }
        
    }   
}
