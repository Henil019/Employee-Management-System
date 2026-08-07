from flask import Flask, request, jsonify
import requests
import pyodbc
from flask_cors import CORS  # FIXED: Changed flask_cores to flask_cors

conn = pyodbc.connect(
    "DRIVER={SQL Server};"
    "SERVER=.\\SQLEXPRESS;"
    "DATABASE=FNLEMS;"
    "Trusted_Connection=yes;"
)

cursor = conn.cursor()

app = Flask(__name__)
CORS(app)

Schema = """
Tables:

Employees(CompanyId, DepartmentId, ExecutiveId, EmployeeCode, FirstName, LastName, Email, MobileNo, Username, Password, Gender, DOB, JoiningDate, Designation, Salary, Address, City, State, Country, Pincode, Status, CreatedDate, ModifiedDate)

Projects(CompanyId, ProjectName, Description, StartDate, EndDate, Status, CreatedDate, ModifiedDate)

ProjectAssignments(ProjectId, EmployeeId, Role, AssignedDate)

FinanceTasks(CompanyId, Title, Description, FinanceRole, AssignedToEmployeeId, Status, DueDate, CreatedDate, ModifiedDate)

Leaves(EmployeeId, LeaveType, FromDate, ToDate, TotalDays, Reason, Status, ApprovedBy, ApprovedDate, CreatedDate, ModifiedDate)

Payroll(PayrollCode, CompanyId, EmployeeId, BasicSalary, Bonus, Deduction, NetSalary, SalaryMonth, SalaryYear, PaymentStatus, PaymentDate, CreatedDate, ModifiedDate)

Departments(DepartmentId, CompanyId, DepartmentName, DepartmentCode, Description, Status, CreatedDate, ModifiedDate)
"""

@app.route('/ask', methods=['POST'])
def ask():
    question = request.json['question']
    
    prompt = f"""
    You are an expert SQL Server (T-SQL) developer. 
    Your task is to write a valid SQL Server query to answer the user's question.

    Rules:
    1. ONLY return the SQL query text. Do not provide any explanation or markdown formatting like ```sql.
    2. Use valid SQL Server syntax (T-SQL). For example, use TOP instead of LIMIT.
    3. Use ONLY the provided schema and relationships below. Do not invent columns or tables.
    4. When joining tables, use the specified foreign keys.

    Database Schema:
    {Schema}

    Question: {question}
    SQL Query:
    """

    # FIXED: Indentation aligned
    response = requests.post(
        'http://localhost:11434/api/generate',
        json={
            'model': 'llama3.1:8b', 
            'prompt': prompt,
            'stream': False
        }  
    )
    
    answer = response.json()['response']
    sql = answer.strip()
    
    # FIXED: Indentation aligned
    if sql.startswith("```sql"):
        sql = sql[6:]
    if sql.startswith("```"):
        sql = sql[3:]
    if sql.endswith("```"):
        sql = sql[:-3]
    sql = sql.strip()

    try:
        cursor.execute(sql)
        
        # FIXED: Indentation aligned
        if cursor.description:
            columns = [column[0] for column in cursor.description]
            rows = cursor.fetchall()
            data = [list(row) for row in rows]
        else:
            columns = []
            data = []
        
        return jsonify({
            'sql': sql,
            'columns': columns,
            'data': data
        })
        
    except Exception as e: # FIXED: Indentation aligned with 'try'
        return jsonify({
            'sql': sql,
            'columns': ['Error'],
            'data': [[str(e)]]
        }) # FIXED: Added the missing closing parenthesis


if __name__ == '__main__':
    app.run(port=5000)