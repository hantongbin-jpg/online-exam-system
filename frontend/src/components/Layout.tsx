import React from 'react';
import { Layout, Menu, Dropdown, Avatar, Space } from 'antd';
import {
  DashboardOutlined,
  FileTextOutlined,
  HistoryOutlined,
  RobotOutlined,
  UserOutlined,
  LogoutOutlined,
  TeamOutlined,
  BookOutlined,
  FormOutlined,
} from '@ant-design/icons';
import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';

const { Header, Sider, Content } = Layout;

const MainLayout: React.FC = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const getMenuItems = () => {
    const baseItems = [
      {
        key: '/dashboard',
        icon: <DashboardOutlined />,
        label: '仪表盘',
      },
      {
        key: '/exams',
        icon: <FileTextOutlined />,
        label: user?.role === 'Student' ? '我的考试' : '考试管理',
      },
    ];

    if (user?.role === 'Student') {
      baseItems.push({
        key: '/records',
        icon: <HistoryOutlined />,
        label: '历史成绩',
      });
    }

    baseItems.push({
      key: '/ai-assistant',
      icon: <RobotOutlined />,
      label: 'AI助手',
    });

    if (user?.role !== 'Student') {
      baseItems.push({
        key: '/exam-manage',
        icon: <FormOutlined />,
        label: '试卷管理',
      });
    }

    if (user?.role === 'Admin' || user?.role === 'HeadTeacher') {
      baseItems.push({
        key: '/students',
        icon: <TeamOutlined />,
        label: '学生管理',
      });
    }

    if (user?.role === 'Admin') {
      baseItems.push({
        key: '/classes',
        icon: <BookOutlined />,
        label: '班级管理',
      });
    }

    return baseItems;
  };

  const handleMenuClick = (info: { key: string }) => {
    navigate(info.key);
  };

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const userMenuItems = [
    {
      key: 'profile',
      icon: <UserOutlined />,
      label: '个人信息',
    },
    {
      key: 'logout',
      icon: <LogoutOutlined />,
      label: '退出登录',
      onClick: handleLogout,
    },
  ];

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Sider collapsible>
        <div style={{ height: 32, margin: 16, background: 'rgba(255, 255, 255, 0.2)', borderRadius: 6, display: 'flex', alignItems: 'center', justifyContent: 'center', color: '#fff', fontWeight: 'bold' }}>
          考试系统
        </div>
        <Menu
          theme="dark"
          mode="inline"
          selectedKeys={[location.pathname]}
          items={getMenuItems()}
          onClick={handleMenuClick}
        />
      </Sider>
      <Layout>
        <Header style={{ padding: '0 24px', background: '#fff', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <h2 style={{ margin: 0 }}>在线考试系统</h2>
          <Dropdown menu={{ items: userMenuItems }} placement="bottomRight">
            <Space style={{ cursor: 'pointer' }}>
              <Avatar icon={<UserOutlined />} />
              <span>{user?.realName}</span>
              <span style={{ color: '#999', fontSize: 12 }}>
                ({user?.role === 'Student' ? '学生' : user?.role === 'Admin' ? '管理员' : user?.role === 'HeadTeacher' ? '班主任' : '代课老师'})
              </span>
            </Space>
          </Dropdown>
        </Header>
        <Content className="site-layout-content">
          <Outlet />
        </Content>
      </Layout>
    </Layout>
  );
};

export default MainLayout;
