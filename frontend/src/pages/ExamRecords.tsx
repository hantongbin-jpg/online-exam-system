import React, { useEffect, useState } from 'react';
import { Table, Tag, Card, message, Spin, Empty } from 'antd';
import { useAuth } from '../contexts/AuthContext';
import { examService } from '../services/auth';
import type { ExamRecordDto } from '../types';

const ExamRecords: React.FC = () => {
  const { user } = useAuth();
  const [records, setRecords] = useState<ExamRecordDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchRecords = async () => {
      try {
        if (user?.role === 'Student') {
          const data = await examService.getMyRecords();
          setRecords(data);
        }
      } catch (error) {
        console.error('获取考试记录失败:', error);
        message.error('获取考试记录失败');
      } finally {
        setLoading(false);
      }
    };

    fetchRecords();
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
      title: '班级',
      dataIndex: 'className',
      key: 'className',
    },
    {
      title: '得分',
      key: 'score',
      render: (_: unknown, record: ExamRecordDto) => (
        <span className={record.isPassed ? 'score-passed' : 'score-failed'}>
          {record.score} / {record.totalScore}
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
    {
      title: '提交时间',
      dataIndex: 'submitTime',
      key: 'submitTime',
      render: (text: string) => text ? new Date(text).toLocaleString('zh-CN') : '-',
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
      <h2 style={{ marginBottom: 24 }}>历史成绩</h2>

      {records.length === 0 ? (
        <Empty description="暂无考试记录" />
      ) : (
        <Card>
          <Table
            columns={columns}
            dataSource={records}
            rowKey="id"
            pagination={{ pageSize: 10 }}
          />
        </Card>
      )}
    </div>
  );
};

export default ExamRecords;
