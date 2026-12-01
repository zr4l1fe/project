import tkinter as tk
from tkinter import messagebox
import random
puzzle, solution, cells = [], [], []
def generate_solution():
    base, side = 3, 9
    pattern = lambda r, c: (base * (r % base) + r // base + c) % side
    shuffle = lambda: [g * base + r for g in random.sample(range(base), base) for r in random.sample(range(base), base)]
    rows, cols, numbers = shuffle(), shuffle(), random.sample(range(1, 10), 9)
    return [[numbers[pattern(r, c)] for c in cols] for r in rows]
def generate_puzzle():
    global puzzle, solution
    solution = generate_solution()
    puzzle = [row.copy() for row in solution]
    empty_cells = 35 if difficulty.get() == "Easy" else (45 if difficulty.get() == "Medium" else 52)
    for pos in random.sample(range(81), empty_cells):
        puzzle[pos // 9][pos % 9] = 0
def display_board():
    for i in range(9):
        for j in range(9):
            e = cells[i][j]
            e.config(state="normal")
            e.delete(0, tk.END)
            if puzzle[i][j] != 0:
                e.insert(0, str(puzzle[i][j]))
                e.config(state="readonly", readonlybackground="#C9DDF0", fg="#24476B")
            else:
                e.config(state="normal", bg="white", fg="#1765A3")
def new_game():
    generate_puzzle()
    display_board()
def reset_game():
    display_board()
def check_answer():
    for i in range(9):
        for j in range(9):
            val = cells[i][j].get()
            if val == "":
                messagebox.showwarning("Incomplete", "Please fill all the empty boxes!")
                return
            if not val.isdigit() or not (1 <= int(val) <= 9):
                messagebox.showerror("Invalid Number", "Enter numbers from 1 to 9 only!")
                return
            if int(val) != solution[i][j]:
                messagebox.showerror("Incorrect", "Some answers are incorrect. Try again!")
                return
    messagebox.showinfo("Congratulations!", "You completed the Sudoku puzzle!")

root = tk.Tk()
root.title("Sudoku Master")
root.geometry("570x750")
root.configure(bg="#EAF2F8")
root.resizable(False, False)

tk.Label(root, text="SUDOKU MASTER", font=("Arial", 24, "bold"), bg="#EAF2F8", fg="#24476B").pack(pady=10)
tk.Label(root, text="Challenge your brain!", font=("Arial", 12), bg="#EAF2F8", fg="#52677D").pack()

difficulty = tk.StringVar(value="Easy")
tk.Label(root, text="Select Difficulty:", font=("Arial", 11, "bold"), bg="#EAF2F8", fg="#24476B").pack(pady=5)
tk.OptionMenu(root, difficulty, "Easy", "Medium", "Hard").pack()

board_frame = tk.Frame(root, bg="#24476B")
board_frame.pack(pady=15)

for i in range(9):
    row = []
    for j in range(9):
        e = tk.Entry(board_frame, width=2, font=("Arial", 16, "bold"), justify="center", relief="solid", bd=1)
        e.grid(row=i, column=j, padx=(2 if j % 3 == 0 else 0), pady=(2 if i % 3 == 0 else 0), ipadx=5, ipady=7)
        row.append(e)
    cells.append(row)

for text, cmd, bg, fg in [("NEW GAME", new_game, "#315F91", "white"), 
                          ("CHECK ANSWER", check_answer, "#315F91", "white"), 
                          ("RESET GAME", reset_game, "#D7E5F2", "#24476B")]:
    tk.Button(root, text=text, font=("Arial", 12, "bold"), bg=bg, fg=fg, width=20, command=cmd).pack(pady=6)

tk.Label(root, text="Blue boxes = Fixed numbers\nWhite boxes = Your answers", font=("Arial", 10), bg="#EAF2F8", fg="#52677D").pack(pady=12)

new_game()
root.mainloop()	
