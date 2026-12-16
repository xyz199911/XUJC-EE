# 基础继承（基础）
class Animal:
    def __init__(self, name):
        self.name = name

    def speak(self):
        return f"{self.name} 发出叫声"

    def move(self):
        return f"{self.name} 在移动"


class Dog(Animal):       # 继承自 Animal
    pass                  # 什么都不写，直接用父类的内容


d = Dog("旺财")
print(d.speak())
print(d.move())
