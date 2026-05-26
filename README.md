# 在线考试系统 - 技术实现说明

## 项目概述

本系统是一个专门针对学生在线考试的系统，结合RBAC权限管理，支持班主任查看班级所有学科成绩、代课老师查看对应学科成绩、学生参加考试并查看历史成绩，以及AI智能体辅助学习。

## 技术架构

### 后端技术栈
- **框架**: .NET 10 (ASP.NET Core Web API)
- **ORM**: Entity Framework Core 10
- **数据库**: SQL Server
- **认证**: JWT (JSON Web Token)
- **文档**: Swagger/OpenAPI

### 前端技术栈
- **框架**: React 19 + TypeScript
- **构建工具**: Vite 6
- **UI组件库**: Ant Design 5
- **路由**: React Router 7
- **HTTP客户端**: Axios

## 项目结构

```
在线考试系统/
├── src/
│   ├── OnlineExamSystem.API/          # Web API 项目
│   │   ├── Controllers/               # API 控制器
│   │   │   ├── AuthController.cs      # 认证控制器
│   │   │   ├── UsersController.cs     # 用户管理控制器
│   │   │   ├── ExamsController.cs     # 考试管理控制器
│   │   │   ├── ClassesController.cs   # 班级管理控制器
│   │   │   ├── SubjectsController.cs  # 学科管理控制器
│   │   │   └── AIController.cs        # AI智能体控制器
│   │   ├── Program.cs                 # 应用入口
│   │   └── appsettings.json           # 配置文件
│   │
│   ├── OnlineExamSystem.Data/         # 数据层
│   │   ├── Entities/                  # 实体类
│   │   │   ├── User.cs                # 用户实体
│   │   │   ├── Class.cs               # 班级实体
│   │   │   ├── Subject.cs             # 学科实体
│   │   │   ├── Exam.cs                # 考试实体
│   │   │   ├── Question.cs            # 题目实体
│   │   │   ├── ExamRecord.cs          # 考试记录实体
│   │   │   └── Answer.cs              # 答案实体
│   │   ├── DTOs/                      # 数据传输对象
│   │   ├── Enums/                     # 枚举类型
│   │   └── ApplicationDbContext.cs    # 数据库上下文
│   │
│   ├── OnlineExamSystem.Services/     # 服务层
│   │   ├── Interfaces/                # 服务接口
│   │   └── Implementations/           # 服务实现
│   │
│   └── frontend/                      # React 前端项目
│       ├── src/
│       │   ├── components/            # 组件
│       │   ├── contexts/              # 上下文
│       │   ├── pages/                 # 页面
│       │   ├── services/              # API服务
│       │   └── types/                 # 类型定义
│       └── package.json
│
└── tests/
    └── OnlineExamSystem.Tests/        # 单元测试项目
```

## 核心功能实现

### 1. RBAC权限管理

系统实现了四级角色权限控制：

| 角色 | 权限说明 |
|------|----------|
| Admin (系统管理员) | 管理所有用户、班级、学科、考试 |
| HeadTeacher (班主任) | 查看对应班级学生的所有学科考试成绩 |
| SubjectTeacher (代课老师) | 查看对应学科的学生考试成绩 |
| Student (学生) | 参加考试、查看自己的历史成绩、使用AI助手 |

### 2. 用户认证

- 使用 JWT Token 进行身份验证
- 密码使用 SHA256 加密存储
- Token 有效期为 24 小时

### 3. 考试管理

- 支持创建、编辑、删除考试
- 支持添加选择题（A/B/C/D选项）
- 学生开始考试后自动创建考试记录
- 提交试卷后自动计算分数
- 考试时间控制（自动提交）

### 4. 成绩管理

- 学生提交试卷后立即显示分数
- 支持查看历史成绩列表
- 显示及格/不及格状态
- 班主任可查看班级所有学生成绩
- 代课老师可查看对应学科成绩

### 5. AI智能体模块

- 支持学科相关问答
- 提供个性化学习建议
- 题目解释功能
- 基于考试成绩的学习分析

## 数据库设计

### 主要数据表

1. **Users** - 用户表
2. **Classes** - 班级表
3. **Subjects** - 学科表
4. **Exams** - 考试表
5. **Questions** - 题目表
6. **ExamRecords** - 考试记录表
7. **Answers** - 答案表

### 初始数据

系统初始化时自动创建以下数据：

**默认用户（密码均为：123456）**
| 用户名 | 姓名 | 角色 | 说明 |
|--------|------|------|------|
| admin | 系统管理员 | Admin | 系统管理员 |
| headteacher1 | 张老师 | HeadTeacher | 一年级一班班主任 |
| teacher_math | 李老师 | SubjectTeacher | 数学代课老师 |
| teacher_eng | 王老师 | SubjectTeacher | 英语代课老师 |
| student1 | 赵同学 | Student | 一年级一班学生 |
| student2 | 钱同学 | Student | 一年级一班学生 |
| student3 | 孙同学 | Student | 一年级二班学生 |

**默认学科**: 语文、数学、英语、物理、化学

**默认班级**: 一年级一班、一年级二班、二年级一班

## API 接口列表

### 认证相关
| 接口 | 方法 | 说明 |
|------|------|------|
| `/api/auth/login` | POST | 用户登录 |
| `/api/auth/me` | GET | 获取当前用户信息 |
| `/api/auth/change-password` | POST | 修改密码 |

### 用户管理
| 接口 | 方法 | 说明 | 权限 |
|------|------|------|------|
| `/api/users` | GET | 获取用户列表 | Admin, HeadTeacher |
| `/api/users/{id}` | GET | 获取用户详情 | 所有认证用户 |
| `/api/users` | POST | 创建用户 | Admin |
| `/api/users/{id}` | PUT | 更新用户 | Admin |
| `/api/users/{id}` | DELETE | 删除用户 | Admin |
| `/api/users/class/{classId}/students` | GET | 获取班级学生 | Admin, HeadTeacher |

### 考试管理
| 接口 | 方法 | 说明 | 权限 |
|------|------|------|------|
| `/api/exams` | GET | 获取考试列表 | 所有认证用户 |
| `/api/exams/{id}` | GET | 获取考试详情 | 所有认证用户 |
| `/api/exams` | POST | 创建考试 | Admin, HeadTeacher, SubjectTeacher |
| `/api/exams/{id}/status` | PUT | 更新考试状态 | Admin, HeadTeacher, SubjectTeacher |
| `/api/exams/{id}` | DELETE | 删除考试 | Admin, HeadTeacher |
| `/api/exams/{id}/start` | POST | 开始考试 | Student |
| `/api/exams/{id}/submit` | POST | 提交考试 | Student |
| `/api/exams/my-records` | GET | 获取历史成绩 | Student |
| `/api/exams/{id}/records` | GET | 获取考试记录 | Admin, HeadTeacher, SubjectTeacher |

### AI智能体
| 接口 | 方法 | 说明 | 权限 |
|------|------|------|------|
| `/api/ai/ask` | POST | 向AI提问 | 所有认证用户 |
| `/api/ai/study-advice` | GET | 获取学习建议 | Student |
| `/api/ai/explain-question/{id}` | GET | 解释题目 | 所有认证用户 |

## 单元测试结果

| 测试类 | 测试方法 | 状态 |
|--------|----------|------|
| AuthServiceTests | LoginAsync_ValidCredentials_ReturnsLoginResponse | ✅ |
| AuthServiceTests | LoginAsync_InvalidPassword_ReturnsNull | ✅ |
| AuthServiceTests | LoginAsync_NonExistentUser_ReturnsNull | ✅ |
| AuthServiceTests | ChangePasswordAsync_ValidOldPassword_ReturnsTrue | ✅ |
| AuthServiceTests | ChangePasswordAsync_InvalidOldPassword_ReturnsFalse | ✅ |
| AuthServiceTests | HashPassword_SamePassword_ReturnsSameHash | ✅ |
| AuthServiceTests | HashPassword_DifferentPassword_ReturnsDifferentHash | ✅ |
| UserServiceTests | GetUsersAsync_ReturnsAllUsers | ✅ |
| UserServiceTests | GetUsersAsync_FilterByRole_ReturnsFilteredUsers | ✅ |
| UserServiceTests | GetUserByIdAsync_ExistingUser_ReturnsUser | ✅ |
| UserServiceTests | GetUserByIdAsync_NonExistingUser_ReturnsNull | ✅ |
| UserServiceTests | CreateUserAsync_ValidRequest_CreatesUser | ✅ |
| UserServiceTests | UpdateUserAsync_ExistingUser_UpdatesUser | ✅ |
| UserServiceTests | DeleteUserAsync_ExistingUser_SetsInactive | ✅ |
| UserServiceTests | GetStudentsByClassIdAsync_ReturnsStudents | ✅ |
| ExamServiceTests | GetExamsAsync_ReturnsExams | ✅ |
| ExamServiceTests | GetExamByIdAsync_ExistingExam_ReturnsExam | ✅ |
| ExamServiceTests | GetExamByIdAsync_NonExistingExam_ReturnsNull | ✅ |
| ExamServiceTests | CreateExamAsync_ValidRequest_CreatesExam | ✅ |
| ExamServiceTests | UpdateExamStatusAsync_ExistingExam_UpdatesStatus | ✅ |
| ExamServiceTests | StartExamAsync_ValidExam_CreatesRecord | ✅ |
| ExamServiceTests | SubmitExamAsync_ValidSubmission_ReturnsResult | ✅ |
| ExamServiceTests | GetStudentExamRecordsAsync_ReturnsRecords | ✅ |
| ClassServiceTests | GetAllClassesAsync_ReturnsAllClasses | ✅ |
| ClassServiceTests | GetClassByIdAsync_ExistingClass_ReturnsClass | ✅ |
| ClassServiceTests | GetClassByIdAsync_NonExistingClass_ReturnsNull | ✅ |
| SubjectServiceTests | GetAllSubjectsAsync_ReturnsAllSubjects | ✅ |
| SubjectServiceTests | GetSubjectByIdAsync_ExistingSubject_ReturnsSubject | ✅ |
| SubjectServiceTests | GetSubjectByIdAsync_NonExistingSubject_ReturnsNull | ✅ |
| AIServiceTests | AskQuestionAsync_ValidQuestion_ReturnsResponse | ✅ |
| AIServiceTests | GetStudyAdviceAsync_StudentWithRecords_ReturnsAdvice | ✅ |
| AIServiceTests | ExplainQuestionAsync_ExistingQuestion_ReturnsExplanation | ✅ |
| AIServiceTests | ExplainQuestionAsync_NonExistingQuestion_ReturnsError | ✅ |

**测试总计: 33, 通过: 33, 失败: 0**

## 启动说明

### 后端启动

1. 确保已安装 .NET 10 SDK
2. 确保 SQL Server 已启动
3. 修改 `appsettings.json` 中的数据库连接字符串
4. 运行以下命令：

```bash
cd src/OnlineExamSystem.API
dotnet run
```

API 将在 `https://localhost:7001` 启动，Swagger 文档地址：`https://localhost:7001/swagger`

### 前端启动

1. 确保已安装 Node.js 18+
2. 运行以下命令：

```bash
cd frontend
npm install
npm run dev
```

前端将在 `http://localhost:3000` 启动

### 运行单元测试

```bash
dotnet test
```

## 注意事项

1. 首次运行时，系统会自动创建数据库并初始化种子数据
2. 默认用户密码均为 `123456`，生产环境请修改
3. JWT Secret Key 请在生产环境修改为安全的密钥
4. AI智能体模块当前为模拟实现，可接入真实AI服务（如Azure OpenAI）
