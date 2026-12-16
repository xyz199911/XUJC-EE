class Student:
    def __init__(self, name, sid):
        self.name = name          # 公有属性
        self.__sid = sid          # "私有"（名称修饰）

    def get_sid(self):            # getter：公开的读取通道
        return self.__sid


s = Student("小明", "2025001")

# 第一行：公有属性可直接读
print(s.name)

# 第二行：通过 getter 读取私有属性
print(s.get_sid())

# 第三行：名称修饰后仍可访问（能访问，但本不该这么用）
print(s._Student__sid)
