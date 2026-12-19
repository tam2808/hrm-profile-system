import { useState } from 'react';
import { Layout, Menu, Button, Tag, Avatar, Space, Typography } from 'antd';
import {
  TeamOutlined,
  AppstoreOutlined,
  HistoryOutlined,
  CalendarOutlined,
  FileProtectOutlined,
  LogoutOutlined,
  UserOutlined,
  MenuFoldOutlined,
  MenuUnfoldOutlined,
} from '@ant-design/icons';
import { Outlet, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const { Header, Sider, Content } = Layout;
const { Text } = Typography;

const ROLE_COLOR_MAP = {
  ADMIN: 'red',
  HR_MANAGER: 'blue',
  EMPLOYEE: 'green',
};

export default function AdminLayout() {
  const [collapsed, setCollapsed] = useState(false);
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const selectedKey = location.pathname.startsWith('/categories')
    ? '/categories'
    : location.pathname.startsWith('/work-history')
      ? '/work-history'
      : location.pathname.startsWith('/leave-requests')
        ? '/leave-requests'
        : location.pathname.startsWith('/audit-logs')
          ? '/audit-logs'
          : '/employees';

  const menuItems = [
    {
      key: '/employees',
      icon: <TeamOutlined />,
      label: 'Danh sách nhân viên',
    },
    {
      key: '/categories',
      icon: <AppstoreOutlined />,
      label: 'Quản lý danh mục HRM',
    },
    {
      key: '/work-history',
      icon: <HistoryOutlined />,
      label: 'Quá trình công tác',
    },
    {
      key: '/leave-requests',
      icon: <CalendarOutlined />,
      label: 'Nghỉ phép',
    },
    {
      key: '/audit-logs',
      icon: <FileProtectOutlined />,
      label: 'Nhật ký hệ thống',
    },
  ];

  const handleLogout = () => {
    logout();
    navigate('/login', { replace: true });
  };

  return (
    <Layout className="min-h-screen">
      <Sider
        collapsible
        collapsed={collapsed}
        onCollapse={setCollapsed}
        trigger={null}
        width={245}
        theme="dark"
        className="shadow-lg"
      >
        <div className="h-16 flex items-center justify-center border-b border-slate-700 px-3">
          <span className="text-white font-bold text-base tracking-wide truncate">
            {collapsed ? 'HRM' : 'HRM HỒ SƠ NHÂN SỰ'}
          </span>
        </div>

        <Menu
          theme="dark"
          mode="inline"
          selectedKeys={[selectedKey]}
          items={menuItems}
          onClick={({ key }) => navigate(key)}
          className="mt-2"
        />
      </Sider>

      <Layout>
        <Header className="!bg-white !px-6 flex items-center justify-between shadow-sm border-b border-slate-200">
          <div className="flex items-center gap-3">
            <Button
              type="text"
              icon={collapsed ? <MenuUnfoldOutlined /> : <MenuFoldOutlined />}
              onClick={() => setCollapsed(!collapsed)}
            />
            <Text strong className="text-slate-700 hidden sm:inline">
              Phân hệ Quản lý Hồ sơ Nhân sự
            </Text>
          </div>

          <Space size="middle">
            <Space size="small">
              <Avatar icon={<UserOutlined />} className="bg-blue-600" />
              <div className="flex flex-col leading-tight">
                <Text strong className="text-sm">
                  {user?.fullName || user?.username}
                </Text>
                <Tag color={ROLE_COLOR_MAP[user?.roleCode] || 'default'} className="!m-0 text-xs w-fit">
                  {user?.roleCode}
                </Tag>
              </div>
            </Space>

            <Button
              type="primary"
              danger
              ghost
              icon={<LogoutOutlined />}
              onClick={handleLogout}
            >
              Đăng xuất
            </Button>
          </Space>
        </Header>

        <Content className="p-6 bg-slate-50">
          <div className="max-w-7xl mx-auto">
            <Outlet />
          </div>
        </Content>
      </Layout>
    </Layout>
  );
}
