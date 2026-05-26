import React, { useEffect, useState } from 'react';
import { Card, Row, Col, Tag, Button, message, Spin, Empty } from 'antd';
import { PlayCircleOutlined, ClockCircleOutlined, FileTextOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import { examService } from '../services/auth';
import { useAuth } from '../contexts/AuthContext';
import type { ExamDto, ExamRecordDto } from '../types';

const ExamList: React.FC = () => {
  const [exams, setExams] = useState<ExamDto[]>([]);
  const [submittedExamIds, setSubmittedExamIds] = useState<Set<number>>(new Set());
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();
  const { user } = useAuth();

  useEffect(() => {
    const fetchExams = async () => {
      try {
        const data = await examService.getExams();
        setExams(data);
        // 学生：获取已提交的考试记录
        if (user?.role === 'Student') {
          try {
            const records = await examService.getMyRecords();
            const ids = new Set<number>(records.map((r: ExamRecordDto) => r.examId));
            setSubmittedExamIds(ids);
          } catch {
            // ignore
          }
        }
      } catch (error) {
        console.error('获取考试列表失败:', error);
        message.error('获取考试列表失败');
      } finally {
        setLoading(false);
      }
    };

    fetchExams();
  }, [user]);

  const handleStartExam = async (examId: number) => {
    try {
      const response = await examService.startExam(examId);
      navigate(`/exam/${examId}`, { state: { examData: response } });
    } catch (error: unknown) {
      const err = error as { response?: { data?: { message?: string } } };
      message.error(err.response?.data?.message || '无法开始考试');
    }
  };

  const getStatusColor = (status: number) => {
    switch (status) {
      case 0: return 'default';
      case 1: return 'processing';
      case 2: return 'success';
      case 3: return 'error';
      default: return 'default';
    }
  };

  const canStartExam = (exam: ExamDto) => {
    if (user?.role !== 'Student') return false;
    // 已提交过的考试不能再考
    if (submittedExamIds.has(exam.id)) return false;
    if (exam.status === 1) return true;
    // 状态为未开始但在时间窗口内，也可以开始
    if (exam.status === 0) {
      const now = new Date();
      const start = new Date(exam.startTime);
      const end = new Date(exam.endTime);
      return now >= start && now <= end;
    }
    return false;
  };

  const isSubmitted = (exam: ExamDto) => submittedExamIds.has(exam.id);

  if (loading) {
    return (
      <div style={{ textAlign: 'center', padding: '50px' }}>
        <Spin size="large" />
      </div>
    );
  }

  return (
    <div>
      <h2 style={{ marginBottom: 24 }}>
        {user?.role === 'Student' ? '我的考试' : '考试管理'}
      </h2>

      {exams.length === 0 ? (
        <Empty description="暂无考试" />
      ) : (
        <Row gutter={[16, 16]}>
          {exams.map((exam) => (
            <Col key={exam.id} xs={24} sm={12} lg={8} xl={6}>
              <Card
                className="exam-card"
                title={exam.title}
                extra={<Tag color={getStatusColor(exam.status)}>{exam.statusName}</Tag>}
                actions={
                  isSubmitted(exam)
                    ? [
                        <Button type="default" disabled>
                          已完成
                        </Button>,
                      ]
                    : canStartExam(exam)
                    ? [
                        <Button
                          type="primary"
                          icon={<PlayCircleOutlined />}
                          onClick={() => handleStartExam(exam.id)}
                        >
                          开始考试
                        </Button>,
                      ]
                    : undefined
                }
              >
                <p>
                  <FileTextOutlined /> 学科：{exam.subjectName}
                </p>
                <p>
                  <ClockCircleOutlined /> 时长：{exam.durationMinutes}分钟
                </p>
                <p>总分：{exam.totalScore}分</p>
                <p>及格分：{exam.passScore}分</p>
                <p>题目数：{exam.questionCount}题</p>
              </Card>
            </Col>
          ))}
        </Row>
      )}
    </div>
  );
};

export default ExamList;
