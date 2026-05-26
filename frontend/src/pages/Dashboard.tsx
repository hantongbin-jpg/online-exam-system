import React, { useEffect, useState } from 'react';
import { Row, Col, Card, Statistic, Table, Tag, Spin } from 'antd';
import {
  UserOutlined,
  FileTextOutlined,
  TrophyOutlined,
  CheckCircleOutlined,
} from '@ant-design/icons';
import { useAuth } from '../contexts/AuthContext';
import { examService, classService } from '../services/auth';
import type { ExamRecordDto } from '../types';

const Dashboard: React.FC = () => {
  const { user } = useAuth();
  const [loading, setLoading] = useState(true);
  const [stats, setStats] = useState({
    totalStudents: 0,
    totalExams: 0,
    averageScore: 0,
    passRate: 0,
  });
  const [recentRecords, setRecentRecords] = useState<ExamRecordDto[]>([]);

  useEffect(() => {
    const fetchDashboardData = async () => {
      try {
        if (user?.role === 'Student') {
          const records = await examService.getMyRecords();
          setRecentRecords(records.slice(0, 5));
          if (records.length > 0) {
            const avgScore = records.reduce((sum: number, r: ExamRecordDto) => sum + (r.score || 0), 0) / records.length;
            const passedCount = records.filter((r: ExamRecordDto) => r.isPassed).length;
            setStats({
              totalStudents: 0,
              totalExams: records.length,
              averageScore: Math.round(avgScore),
              passRate: Math.round((passedCount / records.length) * 100),
            });
          }
        } else if (user?.role === 'Admin' || user?.role === 'HeadTeacher') {
          const [, exams] = await Promise.all([
            classService.getAllClasses(),
            examService.getExams(),
          ]);
          setStats({
            totalStudents: 0,
            totalExams: exams.length,
            averageScore: 0,
            passRate: 0,
          });
        }
      } catch (error) {
        console.error('获取仪表盘数据失败:', error);
      } finally {
        setLoading(false);
      }
    };

    fetchDashboardData();
  }, [user]);

  const columns = [
    {
      title: '考试名称',
      dataIndex: 'examTitle',
      key: 'examTitle',
    },
    {
      title: '学科',
      dataIndex: 'subjectName',
      key: 'subjectName',
    },
    {
      title: '分数',
      key: 'score',
      render: (_: unknown, record: ExamRecordDto) => (
        <span className={record.isPassed ? 'score-passed' : 'score-failed'}>
          {record.score}/{record.totalScore}
        </span>
      ),
    },
    {
      title: '状态',
      key: 'status',
      render: (_: unknown, record: ExamRecordDto) => (
        <Tag color={record.isPassed ? 'success' : 'error'}>
          {record.isPassed ? '及格' : '不及格'}
        </Tag>
      ),
    },
  ];

  if (loading) {
    return (
      <div style={{ textAlign: 'center', padding: '50px' }}>
        <Spin size="large" />
      </div>
    );
  }

  return (
    <div>
      <h2 style={{ marginBottom: 24 }}>欢迎回来，{user?.realName}！</h2>

      <Row gutter={16} style={{ marginBottom: 24 }}>
        {user?.role === 'Student' ? (
          <>
            <Col span={6}>
              <Card className="dashboard-card">
                <Statistic
                  title="参加考试"
                  value={stats.totalExams}
                  prefix={<FileTextOutlined />}
                />
              </Card>
            </Col>
            <Col span={6}>
              <Card className="dashboard-card">
                <Statistic
                  title="平均分数"
                  value={stats.averageScore}
                  prefix={<TrophyOutlined />}
                  suffix="分"
                />
              </Card>
            </Col>
            <Col span={6}>
              <Card className="dashboard-card">
                <Statistic
                  title="及格率"
                  value={stats.passRate}
                  prefix={<CheckCircleOutlined />}
                  suffix="%"
                />
              </Card>
            </Col>
            <Col span={6}>
              <Card className="dashboard-card">
                <Statistic
                  title="我的班级"
                  value={user?.className || '-'}
                  prefix={<UserOutlined />}
                />
              </Card>
            </Col>
          </>
        ) : (
          <>
            <Col span={6}>
              <Card className="dashboard-card">
                <Statistic
                  title="考试总数"
                  value={stats.totalExams}
                  prefix={<FileTextOutlined />}
                />
              </Card>
            </Col>
            <Col span={6}>
              <Card className="dashboard-card">
                <Statistic
                  title="学生总数"
                  value={stats.totalStudents}
                  prefix={<UserOutlined />}
                />
              </Card>
            </Col>
          </>
        )}
      </Row>

      {user?.role === 'Student' && (
        <Card title="最近考试记录">
          <Table
            columns={columns}
            dataSource={recentRecords}
            rowKey="id"
            pagination={false}
          />
        </Card>
      )}
    </div>
  );
};

export default Dashboard;
