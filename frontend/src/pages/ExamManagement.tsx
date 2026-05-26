import React, { useEffect, useState } from 'react';
import {
  Table, Card, Button, Modal, Form, Input, Select, DatePicker, InputNumber,
  message, Space, Popconfirm, Tag, Divider,
} from 'antd';
import { PlusOutlined, DeleteOutlined, MinusCircleOutlined } from '@ant-design/icons';
import { examService, subjectService, classService } from '../services/auth';
import type { ExamDto } from '../types';

const { RangePicker } = DatePicker;
const { TextArea } = Input;

interface OptionItem {
  id: number;
  name: string;
}

const ExamManagement: React.FC = () => {
  const [exams, setExams] = useState<ExamDto[]>([]);
  const [subjects, setSubjects] = useState<OptionItem[]>([]);
  const [classes, setClasses] = useState<OptionItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [modalVisible, setModalVisible] = useState(false);
  const [form] = Form.useForm();

  const fetchData = async () => {
    setLoading(true);
    try {
      const [examData, subjectData, classData] = await Promise.all([
        examService.getExams(),
        subjectService.getAllSubjects(),
        classService.getAllClasses(),
      ]);
      setExams(examData);
      setSubjects(subjectData);
      setClasses(classData);
    } catch {
      message.error('获取数据失败');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const handleAdd = () => {
    form.resetFields();
    form.setFieldsValue({
      questions: [{ content: '', optionA: '', optionB: '', optionC: '', optionD: '', correctAnswer: 'A', score: 10, sortOrder: 1 }],
    });
    setModalVisible(true);
  };

  const handleDelete = async (id: number) => {
    try {
      const token = localStorage.getItem('token');
      await fetch(`/api/exams/${id}`, {
        method: 'DELETE',
        headers: { Authorization: `Bearer ${token}` },
      });
      message.success('删除成功');
      fetchData();
    } catch {
      message.error('删除失败');
    }
  };

  const handleSubmit = async () => {
    try {
      const values = await form.validateFields();
      const token = localStorage.getItem('token');
      const [startTime, endTime] = values.dateRange;

      const body = {
        title: values.title,
        description: values.description,
        subjectId: values.subjectId,
        classId: values.classId,
        startTime: startTime.toISOString(),
        endTime: endTime.toISOString(),
        durationMinutes: values.durationMinutes,
        totalScore: values.totalScore,
        passScore: values.passScore,
        questions: (values.questions || []).map((q: Record<string, unknown>, i: number) => ({
          content: q.content,
          optionA: q.optionA,
          optionB: q.optionB,
          optionC: q.optionC,
          optionD: q.optionD,
          correctAnswer: q.correctAnswer,
          score: q.score,
          sortOrder: i + 1,
        })),
      };

      await fetch('/api/exams', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` },
        body: JSON.stringify(body),
      });
      message.success('创建考试成功');
      setModalVisible(false);
      fetchData();
    } catch {
      message.error('操作失败，请检查表单');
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

  const columns = [
    { title: 'ID', dataIndex: 'id', key: 'id', width: 60 },
    { title: '考试名称', dataIndex: 'title', key: 'title' },
    { title: '学科', dataIndex: 'subjectName', key: 'subjectName' },
    { title: '班级', dataIndex: 'className', key: 'className' },
    { title: '题目数', dataIndex: 'questionCount', key: 'questionCount' },
    { title: '总分', dataIndex: 'totalScore', key: 'totalScore' },
    { title: '及格分', dataIndex: 'passScore', key: 'passScore' },
    {
      title: '状态', dataIndex: 'statusName', key: 'statusName',
      render: (v: string, record: ExamDto) => <Tag color={getStatusColor(record.status)}>{v}</Tag>,
    },
    {
      title: '操作', key: 'action',
      render: (_: unknown, record: ExamDto) => (
        <Space>
          <Popconfirm title="确定删除该考试？" onConfirm={() => handleDelete(record.id)}>
            <Button type="link" danger icon={<DeleteOutlined />}>删除</Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
        <h2>试卷管理</h2>
        <Button type="primary" icon={<PlusOutlined />} onClick={handleAdd}>创建试卷</Button>
      </div>

      <Card>
        <Table columns={columns} dataSource={exams} rowKey="id" loading={loading} pagination={{ pageSize: 10 }} />
      </Card>

      <Modal
        title="创建试卷"
        open={modalVisible}
        onOk={handleSubmit}
        onCancel={() => setModalVisible(false)}
        width={800}
        destroyOnClose
      >
        <Form form={form} layout="vertical">
          <Form.Item name="title" label="考试名称" rules={[{ required: true, message: '请输入考试名称' }]}>
            <Input placeholder="请输入考试名称" />
          </Form.Item>
          <Form.Item name="description" label="考试描述">
            <TextArea placeholder="请输入考试描述" rows={2} />
          </Form.Item>

          <Space size="large" style={{ display: 'flex' }}>
            <Form.Item name="subjectId" label="学科" rules={[{ required: true, message: '请选择学科' }]} style={{ flex: 1 }}>
              <Select placeholder="选择学科" options={subjects.map(s => ({ label: s.name, value: s.id }))} />
            </Form.Item>
            <Form.Item name="classId" label="班级" rules={[{ required: true, message: '请选择班级' }]} style={{ flex: 1 }}>
              <Select placeholder="选择班级" options={classes.map(c => ({ label: c.name, value: c.id }))} />
            </Form.Item>
          </Space>

          <Form.Item name="dateRange" label="考试时间" rules={[{ required: true, message: '请选择考试时间' }]}>
            <RangePicker showTime style={{ width: '100%' }} />
          </Form.Item>

          <Space size="large" style={{ display: 'flex' }}>
            <Form.Item name="durationMinutes" label="时长(分钟)" rules={[{ required: true }]} style={{ flex: 1 }}>
              <InputNumber min={1} placeholder="120" style={{ width: '100%' }} />
            </Form.Item>
            <Form.Item name="totalScore" label="总分" rules={[{ required: true }]} style={{ flex: 1 }}>
              <InputNumber min={1} placeholder="100" style={{ width: '100%' }} />
            </Form.Item>
            <Form.Item name="passScore" label="及格分" rules={[{ required: true }]} style={{ flex: 1 }}>
              <InputNumber min={1} placeholder="60" style={{ width: '100%' }} />
            </Form.Item>
          </Space>

          <Divider>题目列表</Divider>

          <Form.List name="questions">
            {(fields, { add, remove }) => (
              <>
                {fields.map((field, index) => (
                  <Card
                    key={field.key}
                    size="small"
                    title={`第 ${index + 1} 题`}
                    extra={fields.length > 1 && <MinusCircleOutlined onClick={() => remove(field.name)} />}
                    style={{ marginBottom: 12 }}
                  >
                    <Form.Item
                      {...field}
                      name={[field.name, 'content']}
                      label="题目内容"
                      rules={[{ required: true, message: '请输入题目' }]}
                    >
                      <TextArea placeholder="请输入题目内容" rows={2} />
                    </Form.Item>
                    <Space style={{ display: 'flex' }} wrap>
                      <Form.Item {...field} name={[field.name, 'optionA']} label="A" style={{ width: 170 }}>
                        <Input placeholder="选项A" />
                      </Form.Item>
                      <Form.Item {...field} name={[field.name, 'optionB']} label="B" style={{ width: 170 }}>
                        <Input placeholder="选项B" />
                      </Form.Item>
                      <Form.Item {...field} name={[field.name, 'optionC']} label="C" style={{ width: 170 }}>
                        <Input placeholder="选项C" />
                      </Form.Item>
                      <Form.Item {...field} name={[field.name, 'optionD']} label="D" style={{ width: 170 }}>
                        <Input placeholder="选项D" />
                      </Form.Item>
                    </Space>
                    <Space>
                      <Form.Item
                        {...field}
                        name={[field.name, 'correctAnswer']}
                        label="正确答案"
                        rules={[{ required: true }]}
                        initialValue="A"
                      >
                        <Select style={{ width: 80 }} options={[
                          { label: 'A', value: 'A' },
                          { label: 'B', value: 'B' },
                          { label: 'C', value: 'C' },
                          { label: 'D', value: 'D' },
                        ]} />
                      </Form.Item>
                      <Form.Item
                        {...field}
                        name={[field.name, 'score']}
                        label="分值"
                        rules={[{ required: true }]}
                        initialValue={10}
                      >
                        <InputNumber min={1} style={{ width: 80 }} />
                      </Form.Item>
                    </Space>
                  </Card>
                ))}
                <Button type="dashed" onClick={() => add()} block icon={<PlusOutlined />}>
                  添加题目
                </Button>
              </>
            )}
          </Form.List>
        </Form>
      </Modal>
    </div>
  );
};

export default ExamManagement;
