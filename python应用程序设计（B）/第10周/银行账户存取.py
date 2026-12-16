class BankAccount:
    def __init__(self, initial):
        self.__balance = initial       # 私有余额

    def deposit(self, amount):
        self.__balance += amount

    def withdraw(self, amount):
        if self.__balance >= amount:
            self.__balance -= amount
            return "成功"
        return "失败"

    def balance(self):
        return self.__balance


print("请输入初始余额：")
init = int(input())
print("请输入存入金额：")
deposit_amount = int(input())
print("请输入取出金额：")
withdraw_amount = int(input())

acc = BankAccount(init)
acc.deposit(deposit_amount)
result = acc.withdraw(withdraw_amount)

print("取款结果：", result)
print("当前余额：", acc.balance())
