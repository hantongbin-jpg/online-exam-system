import api from './api';
import type { LoginRequest, LoginResponse, UserInfo } from '../types';

export const authService = {
  async login(request: LoginRequest): Promise<LoginResponse> {
    const response = await api.post<LoginResponse>('/auth/login', request);
    return response.data;
  },

  async getCurrentUser(): Promise<UserInfo> {
    const response = await api.get<UserInfo>('/auth/me');
    return response.data;
  },

  async changePassword(oldPassword: string, newPassword: string): Promise<void> {
    await api.post('/auth/change-password', { oldPassword, newPassword });
  },
};

export const examService = {
  async getExams(params?: { subjectId?: number; classId?: number; status?: number }) {
    const response = await api.get('/exams', { params });
    return response.data;
  },

  async getExamById(id: number) {
    const response = await api.get(`/exams/${id}`);
    return response.data;
  },

  async startExam(examId: number) {
    const response = await api.post(`/exams/${examId}/start`);
    return response.data;
  },

  async submitExam(examId: number, answers: { questionId: number; studentAnswer: string }[]) {
    const response = await api.post(`/exams/${examId}/submit`, {
      examId,
      answers,
    });
    return response.data;
  },

  async getMyRecords() {
    const response = await api.get('/exams/my-records');
    return response.data;
  },

  async getExamRecords(examId: number) {
    const response = await api.get(`/exams/${examId}/records`);
    return response.data;
  },
};

export const userService = {
  async getUsers(params?: { role?: number; classId?: number }) {
    const response = await api.get('/users', { params });
    return response.data;
  },

  async getUserById(id: number) {
    const response = await api.get(`/users/${id}`);
    return response.data;
  },

  async getStudentsByClass(classId: number) {
    const response = await api.get(`/users/class/${classId}/students`);
    return response.data;
  },
};

export const classService = {
  async getAllClasses() {
    const response = await api.get('/classes');
    return response.data;
  },
};

export const subjectService = {
  async getAllSubjects() {
    const response = await api.get('/subjects');
    return response.data;
  },
};

export const aiService = {
  async askQuestion(question: string, subjectId?: number) {
    const response = await api.post('/ai/ask', { question, subjectId });
    return response.data;
  },

  async getStudyAdvice(subjectId?: number) {
    const response = await api.get('/ai/study-advice', { params: { subjectId } });
    return response.data;
  },

  async explainQuestion(questionId: number) {
    const response = await api.get(`/ai/explain-question/${questionId}`);
    return response.data;
  },
};
