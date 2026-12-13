import tkinter as tk
from tkinter import messagebox

# Hardcoded credentials
USERNAME = "admin"
PASSWORD = "password123"

def check_login():
    username = username_entry.get()
    password = password_entry.get()

    if username == USERNAME and password == PASSWORD:
        show_main_menu()
    else:
        messagebox.showerror("Login Failed", "Invalid username or password")

def show_main_menu():
    login_frame.pack_forget()
    main_menu_frame.pack(fill="both", expand=True)

def create_login_frame(root):
    global username_entry, password_entry, login_frame

    login_frame = tk.Frame(root)

    tk.Label(login_frame, text="Username:").pack(pady=(20, 5))
    username_entry = tk.Entry(login_frame)
    username_entry.pack()

    tk.Label(login_frame, text="Password:").pack(pady=(10, 5))
    password_entry = tk.Entry(login_frame, show="*")
    password_entry.pack()

    tk.Button(login_frame, text="Login", command=check_login).pack(pady=20)

    login_frame.pack(fill="both", expand=True)

def create_main_menu_frame(root):
    global main_menu_frame

    main_menu_frame = tk.Frame(root)

    tk.Label(main_menu_frame, text="Main Menu", font=("Helvetica", 14, "bold")).pack(pady=10)

    tk.Button(main_menu_frame, text="View", width=20).pack(pady=5)
    tk.Button(main_menu_frame, text="Add", width=20).pack(pady=5)
    tk.Button(main_menu_frame, text="Delete", width=20).pack(pady=5)
    tk.Button(main_menu_frame, text="Help", width=20).pack(pady=5)

# Main program
root = tk.Tk()
root.title("Login Screen")
root.geometry("300x250")

create_login_frame(root)
create_main_menu_frame(root)

root.mainloop()

