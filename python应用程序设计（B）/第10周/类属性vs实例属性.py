class Student:
    school = "嘉庚学院"          # 类属性 → 所有实例共享

    def __init__(self, name):
        self.name = name        # 实例属性 → 每实例独立


s1 = Student("小明")
s2 = Student("小红")

# 第一步：两个实例的 school 来自类属性，共享且相同
print(s1.school, s2.school)

# 第二步：改实例属性只影响 s1，s2.name 不变
s1.name = "阿明"
print(s1.name, s2.name)

# 第三步：改类属性，所有实例的 school 同步变化
Student.school = "新学院"
print(s1.school, s2.school)
