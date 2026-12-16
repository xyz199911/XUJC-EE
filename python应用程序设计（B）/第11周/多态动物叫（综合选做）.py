# 多态动物叫（综合选做）
class Animal:
    def __init__(self, name):
        self.name = name

    def speak(self):
        return f"{self.name} 发出叫声"


class Dog(Animal):
    def speak(self):
        return f"{self.name} 汪汪叫！"


class Cat(Animal):
    def speak(self):
        return f"{self.name} 喵喵叫~"


print("请输入狗狗名字：")
dog_name = input()
print("请输入猫咪名字：")
cat_name = input()

animal_list = [Dog(dog_name), Cat(cat_name)]
for a in animal_list:
    print(a.speak())
