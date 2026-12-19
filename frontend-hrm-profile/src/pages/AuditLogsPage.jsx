import { useCallback, useEffect, useState } from 'react';
import {
  Card,
  Table,
  Button,
  Input,
  Select,
  Space,
  Tag,
  Typography,
  message,
  Modal,
} from 'antd';
import {
  FileSearchOutlined,
  SearchOutlined,
  PlusCircleOutlined,
  EditOutlined,
  DeleteOutlined,
  LoginOutlined,
} from '@ant-design/icons';
import dayjs from 'dayjs';
import axiosClient from '../api/axiosClient';
import { getVietnameseErrorMessage } from '../utils/errorHelper';

const { Title, Text } = Typography;

const ACTION_MAP = {
  CREATE: { label: 'Thêm mới', color: 'green', icon: <PlusCircleOutlined /> },
  UPDATE: { label: 'Cập nhật', color: 'gold', icon: <EditOutlined /> },
  DELETE: { label: 'Xóa', color: 'red', icon: <DeleteOutlined /> },
  LOGIN: { label: 'Đăng nhập', color: 'blue', icon: <LoginOutlined /> },
};

const TABLE_LABELS = {
  HrEmployee: 'Nhân viên',
  HrLeaveRequest: 'Đơn nghỉ phép',
  HrEmployeeWorkHistory: 'Quá trình công tác',
  HrEmployeeEmployment: 'Bổ nhiệm / Kiêm nhiệm',
  HrEmployeeSalary: 'Diễn biến lương',
  User: 'Tài khoản',
};

export default function AuditLogsPage() {
  const [logs, setLogs] = useState([]);
  const [loading, setLoading] = useState(false);
  const [pagination, setPagination] = useState({ current: 1, pageSize: 20, total: 0 });

  const [keyword, setKeyword] = useState('');
  const [actionFilter, setActionFilter] = useState(undefined);
  const [tableFilter, setTableFilter] = useState(undefined);
  const [detailRecord, setDetailRecord] = useState(null);

  const fetchLogs = useCallback(
    async (page = 1, pageSize = 20) => {
      setLoading(true);
      try {
        const res = await axiosClient.get('/hrm/AuditLogs', {
          params: { page, pageSize, keyword: keyword || undefined, action: actionFilter, tableName: tableFilter },
        });
        setLogs(res.items || []);
        setPagination({ current: res.page, pageSize: res.pageSize, total: res.totalCount });
      } catch (error) {
        message.error(getVietnameseErrorMessage(error, 'Không thể tải nhật ký hệ thống.'));
      } finally {
        setLoading(false);
      }
    },
    [keyword, actionFilter, tableFilter]
  );

  useEffect(() => {
    fetchLogs(1, 20);
  }, [fetchLogs]);

  const prettyJson = (val) => {
    if (!val) return '-';
    try {
      return JSON.stringify(JSON.parse(val), null, 2);
    } catch {
      return val;
    }
  };

  const columns = [
    {
      title: 'Thời gian',
      dataIndex: 'timestamp',
      width: 150,
      render: (val) => dayjs(val).format('DD/MM/YYYY HH:mm:ss'),
    },
    {
      title: 'Người thực hiện',
      dataIndex: 'username',
      render: (val) => val || 'System',
    },
    {
      title: 'Đối tượng',
      dataIndex: 'tableName',
      render: (val) => <Tag color="geekblue">{TABLE_LABELS[val] || val}</Tag>,
    },
    {
      title: 'Bản ghi',
      dataIndex: 'recordID',
      width: 100,
      render: (val) => <Text code>{val}</Text>,
    },
    {
      title: 'Thao tác',
      dataIndex: 'action',
      width: 130,
      render: (val) => {
        const a = ACTION_MAP[val] || { label: val, color: 'default' };
        return (
          <Tag color={a.color} icon={a.icon}>
            {a.label}
          </Tag>
        );
      },
    },
    {
      title: 'Cột thay đổi',
      dataIndex: 'changedColumns',
      ellipsis: true,
      render: (val) => (val ? <Text type="secondary">{val}</Text> : '-'),
    },
    {
      title: '',
      key: 'detail',
      width: 110,
      render: (_, record) => (
        <Button size="small" icon={<FileSearchOutlined />} onClick={() => setDetailRecord(record)}>
          Chi tiết
        </Button>
      ),
    },
  ];

  return (
    <Card className="shadow-sm rounded-xl">
      <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
        <Title level={4} className="!m-0">
          Nhật ký hệ thống (Audit Log)
        </Title>
        <Space>
          <Input
            allowClear
            prefix={<SearchOutlined className="text-slate-400" />}
            placeholder="Tìm theo username, ID bản ghi..."
            style={{ width: 260 }}
            value={keyword}
            onChange={(e) => setKeyword(e.target.value)}
          />
          <Select
            allowClear
            placeholder="Lọc đối tượng"
            style={{ minWidth: 170 }}
            value={tableFilter}
            onChange={setTableFilter}
            options={Object.entries(TABLE_LABELS).map(([value, label]) => ({ value, label }))}
          />
          <Select
            allowClear
            placeholder="Lọc thao tác"
            style={{ minWidth: 140 }}
            value={actionFilter}
            onChange={setActionFilter}
            options={[
              { value: 'CREATE', label: 'Thêm mới' },
              { value: 'UPDATE', label: 'Cập nhật' },
              { value: 'DELETE', label: 'Xóa' },
              { value: 'LOGIN', label: 'Đăng nhập' },
            ]}
          />
        </Space>
      </div>

      <Table
        rowKey="auditID"
        loading={loading}
        columns={columns}
        dataSource={logs}
        size="middle"
        pagination={{
          current: pagination.current,
          pageSize: pagination.pageSize,
          total: pagination.total,
          showSizeChanger: true,
          showTotal: (total) => `Tổng ${total} bản ghi log`,
          onChange: (page, pageSize) => fetchLogs(page, pageSize),
        }}
      />

      <Modal
        title={`Chi tiết thay đổi #${detailRecord?.auditID ?? ''}`}
        open={Boolean(detailRecord)}
        onCancel={() => setDetailRecord(null)}
        footer={null}
        width={720}
      >
        {detailRecord && (
          <div className="grid grid-cols-1 gap-4 mt-4">
            <div>
              <Text strong className="block mb-1">
                Giá trị cũ:
              </Text>
              <pre className="bg-slate-100 rounded p-3 text-xs overflow-auto max-h-60">
                {prettyJson(detailRecord.oldValues)}
              </pre>
            </div>
            <div>
              <Text strong className="block mb-1">
                Giá trị mới:
              </Text>
              <pre className="bg-blue-50 rounded p-3 text-xs overflow-auto max-h-60">
                {prettyJson(detailRecord.newValues)}
              </pre>
            </div>
          </div>
        )}
      </Modal>
    </Card>
  );
}
