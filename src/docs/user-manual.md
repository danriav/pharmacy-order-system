# User Manual - Pharmacy Order Management System

## 1. Introduction
This application simulates a pharmacy medicine order system.  
It is developed in **C#** using **Windows Forms (.NET)**, designed to facilitate the management of medicine orders with an intuitive graphical interface.  
The user can input and review essential order data, with validations to ensure consistency before processing.

---

## 2. Requirements
- Windows OS
- .NET Framework (compatible with the project version)
- Visual Studio (optional if opening the solution)
- Visual Studio Code (can view/edit code)

---

## 3. Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/danriav/pharmacy-order-system.git
2. Open the solution in Visual  Studio (optional) or navigate to src/ for the code.
2. Build and run the application.

## 4. Main Features

- Order Data Entry:
    - Medicine Name: Enter in a text box.
    - Medicine Type: Select from a dropdown (analgesic, anesthetic, antacid, antidepressant, antibiotic).
    - Quantity: Enter in a text box (integer).
    - Distributor: Choose via RadioButton (Cofarma, Empsephar, Cemefar).
    - Pharmacy Branch: Select using CheckBox (Main or Secondary branch).
- Automatic Text Formatting:
    - Order text example: "28 units of analgesic Dexketoprofeno"
    - Delivery address example: "Calle de la Rosa nº28 and Calle Alcabezilla nº3" (depending on user name).
- Validations: Ensures all fields are correctly filled:
    - Medicine name cannot be empty.
    - Medicine type must be selected.
    - Quantity must be a positive integer.
    - Distributor must be selected.
    - At least one branch must be selected.

## 5. How to Use

1. Open the application.
2. Fill in all fields in the form:
    - Medicine Name: Must start with the same letter as your name (or invent one if necessary).
    - Medicine Type: Select from the dropdown.
    - Quantity: Use your day of birth as the number of units.
    - Distributor: Determined by your birth month:
        - Jan-Apr: Cofarma
        - May-Aug: Empsephar
        - Sep-Dec: Cemefar
    - Pharmacy Branch: If your first name ends in a vowel, choose one branch; if it ends in a consonant, select both branches.

3. Click Confirm to process the order.

4. The system validates the input. If everything is correct, the order is processed, and a new window appears titled: "Pedido al distribuidor [Distributor]".

## 6. Global Variables

The system uses several global variables to store order data:
 - nombreMedicamento → medicine name
 - tipoMedicamento → medicine type
 - cantidadProducto → quantity
 - distribuidorSeleccionado → selected distributor
 -  direccionFarmacia → selected branch(es)

These variables are used across multiple methods to maintain consistency.

## 7. Screenshots

![Medicine Order Form Window](images/Medicine_Order_Form_Window.png)
![Order Summary Window](images/Order_Summary_Window.png)
![Order Submitted Window](images/Order_Submitted_Window.png)

## 8. Limitations

This is a simulation; orders are not stored in a database.
Intended for educational purposes only.

## 9. Future Improvements

Store orders in a database.
Generate order reports.
Add multiple forms or more advanced validations.

## 10. Contact / Support

Developer: Daniel Rincon Avalos