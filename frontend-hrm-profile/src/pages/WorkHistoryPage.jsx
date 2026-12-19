import { useCallback, useEffect, useState } from 'react';
import { Card, Table, Input, Select, Tag, Space, Button, Typography, message } from 'antd';
import { SearchOutlined, EyeOutlined, FileTextOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import dayjs from 'dayjs';
import axiosClient from '../api/axiosClient';
import { getVietnameseErrorMessage } from '../utils/errorHelper';

const { Title, Text } = Typography;

export default function WorkHistoryPage() {
  const navigate = useNavigate();
  const [items, setItems] = useState([]);
  const [employees, setEmployees] = useState([]);
  const [loading, setLoading] = useState(false);
  const [keyword, setKeyword] = useState('');
  const [employeeID, setEmployeeID] = useState(undefined);
  const [pagination, setPagination] = useState({ current: 1, pageSize: 10, total: 0 });

  useEffect(() => {
    axiosClient
      .get('/hrm/HrEmployees', { params: { pageSize: 100 } })
      .then((res) => setEmployees(res.items || []))
      .catch(() => {});
  }, []);

  const fetchWorkHistories = useCallback(
    async (page = 1, pageSize = 10) => {
      setLoading(true);
      try {
        const res = await axiosClient.get('/hrm/HrEmployeeWorkHistory', {
          params: {
            keyword: keyword || undefined,
            employeeID,
            page,
            pageSize,
          },
        });
        setItems(res.items || []);
        setPagination({ current: res.page, pageSize: res.pageSize, total: res.totalCount });
      } catch (error) {
        message.error(getVietnameseErrorMessage(error, 'Không thể tải danh sách quá trình công tác.'));
      } finally {
        setLoading(false);
      }
    },
    [keyword, employeeID]
  );

  useEffect(() => {
    fetchWorkHistories(1, 10);
  }, [fetchWorkHistories]);

  const columns = [
    {
      title: 'Nhân viên',
      key: 'employee',
      render: (_, record) => (
        <Space direction="vertical" size={0}>
          <span className="font-medium">{record.employeeFullName}</span>
          <Tag color="blue" className="w-fit">{record.employeeCode}</Tag>
        </Space>
      ),
    },
    {
      title: 'Thời gian',
      key: 'period',
      render: (_, record) => (
        <Space size="small">
          <span>{dayjs(record.fromDate).format('DD/MM/YYYY')}</span>
          <span>–</span>
          {record.toDate ? (
            <span>{dayjs(record.toDate).format('DD/MM/YYYY')}</span>
          ) : (
            <Tag color="green">Hiện tại</Tag>
          )}
        </Space>
      ),
    },
    {
      title: 'Đơn vị công tác',
      dataIndex: 'unitName',
    },
    {
      title: 'Chức vụ',
      dataIndex: 'positionName',
      render: (val) => <Tag color="geekblue">{val}</Tag>,
    },
    {
      title: 'Tệp quyết định',
      dataIndex: 'decisionFileName',
      render: (val) =>
        val ? (
          <Space size={4}>
            <FileTextOutlined className="text-blue-600" />
            <span>{val}</span>
          </Space>
        ) : (
          <Text type="secondary">Không có</Text>
        ),
    },
    {
      title: 'Hồ sơ',
      key: 'detail',
      width: 130,
      render: (_, record) => (
        <Button
          size="small"
          type="link"
          icon={<EyeOutlined />}
          onClick={() => navigate(`/employees/${record.employeeID}`)}
        >
          Chi tiết NV
        </Button>
      ),
    },
  ];

  return (
    <Card className="shadow-sm rounded-xl">
      <Title level={4} className="!mb-4">
        Quá trình công tác toàn hệ thống
      </Title>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-3 mb-4">
        <Input
          allowClear
          prefix={<SearchOutlined className="text-slate-400" />}
          placeholder="Tìm theo đơn vị công tác, mã NV, họ tên..."
          value={keyword}
          onChange={(e) => setKeyword(e.target.value)}
        />
        <Select
          allowClear
          showSearch
          optionFilterProp="label"
          placeholder="Lọc theo nhân viên"
          value={employeeID}
          onChange={setEmployeeID}
          options={employees.map((e) => ({
            value: e.employeeID,
            label: `${e.employeeCode} - ${e.fullName}`,
          }))}
        />
      </div>

      <Table
        rowKey="workHistoryID"
        loading={loading}
        columns={columns}
        dataSource={items}
        pagination={{
          current: pagination.current,
          pageSize: pagination.pageSize,
          total: pagination.total,
          showSizeChanger: true,
          showTotal: (total) => `Tổng ${total} bản ghi`,
          onChange: (page, pageSize) => fetchWorkHistories(page, pageSize),
        }}
      />
    </Card>
  );
}
