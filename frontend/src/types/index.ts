export interface UserInfo {
  id: number;
  username: string;
  realName: string;
  role: string;
  classId?: number;
  className?: string;
  subjectId?: number;
  subjectName?: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiration: string;
  userInfo: UserInfo;
}

export interface ExamDto {
  id: number;
  title: string;
  description?: string;
  subjectId: number;
  subjectName: string;
  classId: number;
  className: string;
  createdByName: string;
  startTime: string;
  endTime: string;
  durationMinutes: number;
  totalScore: number;
  passScore: number;
  status: number;
  statusName: string;
  questionCount: number;
  createdAt: string;
}

export interface QuestionDto {
  id: number;
  content: string;
  optionA?: string;
  optionB?: string;
  optionC?: string;
  optionD?: string;
  score: number;
  sortOrder: number;
}

export interface ExamDetailDto extends ExamDto {
  questions: QuestionDto[];
}

export interface ExamRecordDto {
  id: number;
  examId: number;
  examTitle: string;
  subjectName: string;
  studentId: number;
  studentName: string;
  className: string;
  startTime: string;
  submitTime?: string;
  score?: number;
  totalScore: number;
  isSubmitted: boolean;
  isGraded: boolean;
  isPassed: boolean;
}

export interface StartExamResponse {
  examRecordId: number;
  exam: ExamDetailDto;
  startTime: string;
  endTime: string;
}

export interface UserDto {
  id: number;
  username: string;
  realName: string;
  email?: string;
  phone?: string;
  role: number;
  roleName: string;
  classId?: number;
  className?: string;
  subjectId?: number;
  subjectName?: string;
  isActive: boolean;
  createdAt: string;
}

export interface AIResponse {
  success: boolean;
  answer: string;
  relatedResources?: string[];
  errorMessage?: string;
}
