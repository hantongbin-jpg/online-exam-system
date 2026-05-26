import React, { useEffect, useState } from 'react';
import { Table, Card, Button, Modal, Form, Input, Select, message, Space, Popconfirm } from 'antd';
import { PlusOutlined, EditOutlined, DeleteOutlined } from '@ant-design/icons';
import { classService, userService } from '../services/auth';

interface ClassItem {
  id: number;
  name: string;
  description?: string;
  headTeacherId?: number;
  headTeacher?: { id: number; realName: string };
}

interface TeacherOption {
  id: number;
  realName: string;
}

const ClassManagement: React.FC = () => {
  const [classes, setClasses] = useState<ClassItem[]>([]);
  const [teachers, setTeachers] = useState<TeacherOption[]>([]);
  const [loading, setLoading] = useState(true);
  const [modalVisible, setModalVisible] = useState(false);
  const [editingClass, setEditingClass] = useState<ClassItem | null>(null);
  const [form] = Form.useForm();

  const fetchData = async () => {
    setLoading(true);
    try {
      const [classData, teacherData] = await Promise.all([
        classService.getAllClasses(),
        userService.getUsers({ role: 1 }),
      ]);
      setClasses(classData);
      setTeachers(teacherData);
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
    setEditingClass(null);
    form.resetFields();
    setModalVisible(true);
  };

  const handleEdit = (record: ClassItem) => {
    setEditingClass(record);
    form.setFieldsValue({
      name: record.name,
      description: record.description,
      headTeacherId: record.headTeacherId,
    });
    setModalVisible(true);
  };

  const handleDelete = async (id: number) => {
    try {
      const token = localStorage.getItem('token');
      await fetch(`/api/classes/${id}`, {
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

      if (editingClass) {
        await fetch(`/api/classes/${editingClass.id}`, {
          method: 'PUT',
          headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` },
          body: JSON.stringify(values),
        });
        message.success('更新成功');
      } else {
        await fetch('/api/classes', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` },
          body: JSON.stringify(values),
        });
        message.success('创建成功');
      }
      setModalVisible(false);
      fetchData();
    } catch {
      message.error('操作失败');
    }
  };

  const columns = [
    { title: 'ID', dataIndex: 'id', key: 'id', width: 60 },
    { title: '班级名称', dataIndex: 'name', key: 'name' },
    { title: '描述', dataIndex: 'description', key: 'description', render: (v: string) => v || '-' },
    {
      title: '班主任', key: 'headTeacher',
      render: (_: unknown, record: ClassItem) => record.headTeacher?.realName || '-',
    },
    {
      title: '操作', key: 'action',
      render: (_: unknown, record: ClassItem) => (
        <Space>
          <Button type="link" icon={<EditOutlined />} onClick={() => handleEdit(record)}>编辑</Button>
          <Popconfirm title="确定删除该班级？" onConfirm={() => handleDelete(record.id)}>
            <Button type="link" danger icon={<DeleteOutlined />}>删除</Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
        <h2>班级管理</h2>
        <Button type="primary" icon={<PlusOutlined />} onClick={handleAdd}>添加班级</Button>
      </div>

      <Card>
        <Table columns={columns} dataSource={classes} rowKey="id" loading={loading} pagination={false} />
      </Card>

      <Modal
        title={editingClass ? '编辑班级' : '添加班级'}
        open={modalVisible}
        onOk={handleSubmit}
        onCancel={() => setModalVisible(false)}
        destroyOnClose
      >
        <Form form={form} layout="vertical">
          <Form.Item name="name" label="班级名称" rules={[{ required: true, message: '请输入班级名称' }]}>
            <Input placeholder="请输入班级名称" />
          </Form.Item>
          <Form.Item name="description" label="描述">
            <Input.TextArea placeholder="请输入班级描述" rows={3} />
          </Form.Item>
          <Form.Item name="headTeacherId" label="班主任">
            <Select placeholder="选择班主任" allowClear options={teachers.map(t => ({ label: t.realName, value: t.id }))} />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};

export default ClassManagement;
