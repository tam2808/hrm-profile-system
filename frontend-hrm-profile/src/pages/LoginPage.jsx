import { useState } from 'react';
import { Card, Form, Input, Button, Typography, message } from 'antd';
import { UserOutlined, LockOutlined, IdcardOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getVietnameseErrorMessage } from '../utils/errorHelper';

const { Title, Text } = Typography;

export default function LoginPage() {
  const [loading, setLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();

  const onFinish = async (values) => {
    setLoading(true);
    try {
      await login(values.username, values.password);
      message.success('Đăng nhập thành công!');
      navigate('/employees', { replace: true });
    } catch (error) {
      message.error(getVietnameseErrorMessage(error, 'Đăng nhập thất bại.'));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-slate-900 via-blue-950 to-slate-900 p-4">
      <Card className="w-full max-w-md shadow-2xl rounded-2xl border-0">
        <div className="text-center mb-6">
          <div className="inline-flex items-center justify-center w-14 h-14 rounded-2xl bg-blue-50 text-blue-600 mb-3">
            <IdcardOutlined className="text-3xl" />
          </div>
          <Title level={3} className="!mb-1">
            Quản lý Hồ sơ Nhân sự
          </Title>
          <Text type="secondary">Đăng nhập hệ thống bằng tài khoản được cấp</Text>
        </div>

        <Form
          name="loginForm"
          layout="vertical"
          size="large"
          onFinish={onFinish}
          initialValues={{ username: '', password: '' }}
        >
          <Form.Item
            label="Tên đăng nhập"
            name="username"
            rules={[{ required: true, message: 'Vui lòng nhập tên đăng nhập!' }]}
          >
            <Input prefix={<UserOutlined className="text-slate-400" />} placeholder="Ví dụ: admin" />
          </Form.Item>

          <Form.Item
            label="Mật khẩu"
            name="password"
            rules={[{ required: true, message: 'Vui lòng nhập mật khẩu!' }]}
          >
            <Input.Password
              prefix={<LockOutlined className="text-slate-400" />}
              placeholder="Nhập mật khẩu"
            />
          </Form.Item>

          <Form.Item className="!mb-2">
            <Button type="primary" htmlType="submit" loading={loading} block className="h-11 font-medium">
              Đăng nhập
            </Button>
          </Form.Item>
        </Form>

        <div className="mt-4 pt-4 border-t border-slate-100 text-center text-xs text-slate-500">
          Tài khoản mẫu: <span className="font-semibold">admin</span> / <span className="font-semibold">Admin@123</span>
        </div>
      </Card>
    </div>
  );
}
