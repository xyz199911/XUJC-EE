class Student:
    school = "嘉庚学院"

    def __init__(self, name, age):
        self.name = name
        self.age = age

    def say_hello(self):
        return f"我是{self.name}，{self.age}岁，来自{self.school}"


s1 = Student("小明", 20)
s2 = Student("小红", 21)

print(s1.say_hello())
print(s2.say_hello())
