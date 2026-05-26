import React, { useState, useEffect } from 'react';
import { Card, Radio, Button, message, Result, Progress, Spin, Typography, Tag } from 'antd';
import { ClockCircleOutlined } from '@ant-design/icons';
import { useParams, useNavigate, useLocation } from 'react-router-dom';
import { examService } from '../services/auth';
import type { StartExamResponse, QuestionDto } from '../types';

const { Title, Text } = Typography;

const ExamTaking: React.FC = () => {
  const { examId } = useParams<{ examId: string }>();
  const navigate = useNavigate();
  const location = useLocation();
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [examData, setExamData] = useState<StartExamResponse | null>(null);
  const [answers, setAnswers] = useState<Record<number, string>>({});
  const [timeLeft, setTimeLeft] = useState(0);
  const [submitted, setSubmitted] = useState(false);
  const [result, setResult] = useState<{ score: number; totalScore: number; isPassed: boolean } | null>(null);

  useEffect(() => {
    const initExam = async () => {
      try {
        const stateData = location.state as { examData?: StartExamResponse } | null;
        if (stateData?.examData) {
          setExamData(stateData.examData);
          const endTime = new Date(stateData.examData.endTime).getTime();
          const now = Date.now();
          setTimeLeft(Math.max(0, Math.floor((endTime - now) / 1000)));
        } else if (examId) {
          const response = await examService.startExam(parseInt(examId));
          setExamData(response);
          const endTime = new Date(response.endTime).getTime();
          const now = Date.now();
          setTimeLeft(Math.max(0, Math.floor((endTime - now) / 1000)));
        }
      } catch (error) {
        message.error('无法开始考试');
        navigate('/exams');
      } finally {
        setLoading(false);
      }
    };

    initExam();
  }, [examId, location.state, navigate]);

  useEffect(() => {
    if (timeLeft <= 0 || submitted) return;

    const timer = setInterval(() => {
      setTimeLeft((prev) => {
        if (prev <= 1) {
          clearInterval(timer);
          handleSubmit();
          return 0;
        }
        return prev - 1;
      });
    }, 1000);

    return () => clearInterval(timer);
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [timeLeft, submitted]);

  const handleAnswerChange = (questionId: number, value: string) => {
    setAnswers((prev) => ({ ...prev, [questionId]: value }));
  };

  const handleSubmit = async () => {
    if (submitting || submitted) return;

    setSubmitting(true);
    try {
      const answerList = Object.entries(answers).map(([questionId, studentAnswer]) => ({
        questionId: parseInt(questionId),
        studentAnswer,
      }));

      const response = await examService.submitExam(parseInt(examId!), answerList);
      setResult(response);
      setSubmitted(true);
      message.success('考试提交成功！');
    } catch (error) {
      message.error('提交考试失败');
    } finally {
      setSubmitting(false);
    }
  };

  const formatTime = (seconds: number) => {
    const hours = Math.floor(seconds / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const secs = seconds % 60;
    return `${hours.toString().padStart(2, '0')}:${minutes.toString().padStart(2, '0')}:${secs.toString().padStart(2, '0')}`;
  };

  if (loading) {
    return (
      <div style={{ textAlign: 'center', padding: '50px' }}>
        <Spin size="large" />
      </div>
    );
  }

  if (submitted && result) {
    return (
      <Result
        status={result.isPassed ? 'success' : 'warning'}
        title={result.isPassed ? '恭喜你通过考试！' : '考试结束'}
        subTitle={
          <div>
            <p>你的得分：{result.score} / {result.totalScore}</p>
            <p>{result.isPassed ? '已达到及格线' : '未达到及格线'}</p>
          </div>
        }
        extra={[
          <Button type="primary" key="records" onClick={() => navigate('/records')}>
            查看历史成绩
          </Button>,
          <Button key="exams" onClick={() => navigate('/exams')}>
            返回考试列表
          </Button>,
        ]}
      />
    );
  }

  if (!examData) {
    return <div>考试数据加载失败</div>;
  }

  const answeredCount = Object.keys(answers).length;
  const totalQuestions = examData.exam.questions.length;

  return (
    <div>
      <div style={{ position: 'sticky', top: 0, zIndex: 100, background: '#fff', padding: '16px', boxShadow: '0 2px 8px rgba(0,0,0,0.1)' }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Title level={4} style={{ margin: 0 }}>{examData.exam.title}</Title>
          <div style={{ display: 'flex', alignItems: 'center', gap: 16 }}>
            <Text>
              <ClockCircleOutlined /> 剩余时间：
              <Text strong type={timeLeft < 300 ? 'danger' : undefined}>
                {formatTime(timeLeft)}
              </Text>
            </Text>
            <Progress
              type="circle"
              percent={Math.round((answeredCount / totalQuestions) * 100)}
              size={40}
              format={() => `${answeredCount}/${totalQuestions}`}
            />
            <Button
              type="primary"
              danger
              loading={submitting}
              onClick={handleSubmit}
            >
              提交试卷
            </Button>
          </div>
        </div>
      </div>

      <div style={{ padding: '24px' }}>
        {examData.exam.questions.map((question: QuestionDto, index: number) => (
          <Card
            key={question.id}
            style={{ marginBottom: 16 }}
            title={
              <span>
                第 {index + 1} 题（{question.score}分）
                {answers[question.id] && <Tag color="blue" style={{ marginLeft: 8 }}>已答</Tag>}
              </span>
            }
          >
            <p style={{ fontSize: 16, marginBottom: 16 }}>{question.content}</p>
            <Radio.Group
              onChange={(e) => handleAnswerChange(question.id, e.target.value)}
              value={answers[question.id]}
              style={{ display: 'flex', flexDirection: 'column', gap: 8 }}
            >
              {question.optionA && <Radio value="A">A. {question.optionA}</Radio>}
              {question.optionB && <Radio value="B">B. {question.optionB}</Radio>}
              {question.optionC && <Radio value="C">C. {question.optionC}</Radio>}
              {question.optionD && <Radio value="D">D. {question.optionD}</Radio>}
            </Radio.Group>
          </Card>
        ))}
      </div>
    </div>
  );
};

export default ExamTaking;
