import { useCallback, useEffect, useState } from 'react';
import {
  Card,
  Table,
  Button,
  Select,
  Space,
  Modal,
  Form,
  Input,
  DatePicker,
  Tag,
  Typography,
  message,
  Descriptions,
  Statistic,
  Row,
  Col,
} from 'antd';
import {
  PlusOutlined,
  CheckOutlined,
  CloseOutlined,
  CalendarOutlined,
} from '@ant-design/icons';
import dayjs from 'dayjs';
import axiosClient from '../api/axiosClient';
import { useAuth } from '../context/AuthContext';
import { getVietnameseErrorMessage } from '../utils/errorHelper';

const { Title, Text } = Typography;

const LEAVE_TYPES = [
  { value: 1, label: 'Nghỉ phép năm' },
  { value: 2, label: 'Nghỉ ốm' },
  { value: 3, label: 'Nghỉ không lương' },
  { value: 4, label: 'Nghỉ thai sản' },
];

const STATUS_MAP = {
  0: { label: 'Chờ duyệt', color: 'gold' },
  1: { label: 'Đã duyệt', color: 'green' },
  2: { label: 'Từ chối', color: 'red' },
  3: { label: 'Đã hủy', color: 'default' },
};

export default function LeaveRequestsPage() {
  const { canEdit } = useAuth();

  const [leaves, setLeaves] = useState([]);
  const [loading, setLoading] = useState(false);
  const [pagination, setPagination] = useState({ current: 1, pageSize: 10, total: 0 });
  const [employees, setEmployees] = useState([]);
  const [statusFilter, setStatusFilter] = useState(undefined);

  const [createOpen, setCreateOpen] = useState(false);
  const [detailRecord, setDetailRecord] = useState(null);
  const [saving, setSaving] = useState(false);
  const [form] = Form.useForm();

  const fetchLeaves = useCallback(
    async (page = 1, pageSize = 10) => {
      setLoading(true);
      try {
        const res = await axiosClient.get('/hrm/HrLeaveRequests', {
          params: { page, pageSize, status: statusFilter },
        });
        setLeaves(res.items || []);
        setPagination({ current: res.page, pageSize: res.pageSize, total: res.totalCount });
      } catch (error) {
        message.error(getVietnameseErrorMessage(error, 'Không thể tải danh sách đơn nghỉ phép.'));
      } finally {
        setLoading(false);
      }
    },
    [statusFilter]
  );

  useEffect(() => {
    fetchLeaves(1, 10);
  }, [fetchLeaves]);

  useEffect(() => {
    axiosClient
      .get('/hrm/HrEmployees', { params: { pageSize: 100 } })
      .then((res) => setEmployees(res.items || []))
      .catch(() => {});
  }, []);

  const handleCreate = async () => {
    try {
      const values = await form.validateFields();
      setSaving(true);
      await axiosClient.post('/hrm/HrLeaveRequests', {
        employeeID: values.employeeID,
        leaveType: values.leaveType,
        fromDate: values.range[0].format('YYYY-MM-DD'),
        toDate: values.range[1].format('YYYY-MM-DD'),
        reason: values.reason,
      });
      message.success('Tạo đơn nghỉ phép thành công! Đơn đang chờ duyệt.');
      setCreateOpen(false);
      form.resetFields();
      fetchLeaves(1, pagination.pageSize);
    } catch (error) {
      if (error?.errorFields) return;
      message.error(getVietnameseErrorMessage(error));
    } finally {
      setSaving(false);
    }
  };

  const handleDecision = async (record, approve) => {
    try {
      await axiosClient.put(`/hrm/HrLeaveRequests/${record.leaveID}/decision`, {
        approve,
        note: null,
      });
      message.success(approve ? 'Đã duyệt đơn nghỉ phép!' : 'Đã từ chối đơn nghỉ phép.');
      fetchLeaves(pagination.current, pagination.pageSize);
    } catch (error) {
      message.error(getVietnameseErrorMessage(error));
    }
  };

  const handleCancel = async (id) => {
    try {
      await axiosClient.delete(`/hrm/HrLeaveRequests/${id}`);
      message.success('Đã hủy đơn nghỉ phép.');
      fetchLeaves(pagination.current, pagination.pageSize);
    } catch (error) {
      message.error(getVietnameseErrorMessage(error));
    }
  };

  const openDetail = (record) => setDetailRecord(record);

  const columns = [
    {
      title: 'Nhân viên',
      key: 'employee',
      render: (_, r) => (
        <div className="flex flex-col leading-tight">
          <Text strong>{r.employeeFullName}</Text>
          <Tag color="blue" className="w-fit">{r.employeeCode}</Tag>
        </div>
      ),
    },
    {
      title: 'Loại nghỉ',
      dataIndex: 'leaveTypeName',
      render: (val) => <Tag color="purple">{val}</Tag>,
    },
    {
      title: 'Từ ngày',
      dataIndex: 'fromDate',
      width: 110,
      render: (val) => dayjs(val).format('DD/MM/YYYY'),
    },
    {
      title: 'Đến ngày',
      dataIndex: 'toDate',
      width: 110,
      render: (val) => dayjs(val).format('DD/MM/YYYY'),
    },
    {
      title: 'Số ngày',
      dataIndex: 'numberOfDays',
      width: 80,
      render: (val) => <Text strong>{val}</Text>,
    },
    {
      title: 'Lý do',
      dataIndex: 'reason',
      ellipsis: true,
      render: (val) => val || '-',
    },
    {
      title: 'Trạng thái',
      dataIndex: 'status',
      width: 110,
      render: (val) => {
        const s = STATUS_MAP[val] || { label: 'Không rõ', color: 'default' };
        return <Tag color={s.color}>{s.label}</Tag>;
      },
    },
    {
      title: 'Thao tác',
      key: 'actions',
      width: 240,
      render: (_, record) => (
        <Space size="small">
          <Button size="small" onClick={() => openDetail(record)}>
            Chi tiết
          </Button>
          {canEdit && record.status === 0 && (
            <>
              <Button
                size="small"
                type="primary"
                icon={<CheckOutlined />}
                onClick={() => handleDecision(record, true)}
              >
                Duyệt
              </Button>
              <Button
                size="small"
                danger
                icon={<CloseOutlined />}
                onClick={() => handleDecision(record, false)}
              >
                Từ chối
              </Button>
            </>
          )}
          {!canEdit && record.status === 0 && (
            <Button size="small" danger onClick={() => handleCancel(record.leaveID)}>
              Hủy đơn
            </Button>
          )}
        </Space>
      ),
    },
  ];

  const pendingCount = leaves.filter((l) => l.status === 0).length;

  return (
    <Card className="shadow-sm rounded-xl">
      <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
        <Title level={4} className="!m-0">
          <CalendarOutlined className="mr-2 text-blue-600" />
          Quản lý Nghỉ phép
        </Title>
        <Space>
          <Select
            allowClear
            placeholder="Lọc trạng thái"
            style={{ minWidth: 160 }}
            value={statusFilter}
            onChange={(v) => setStatusFilter(v)}
            options={Object.entries(STATUS_MAP).map(([value, s]) => ({
              value: Number(value),
              label: s.label,
            }))}
          />
          <Button
            type="primary"
            icon={<PlusOutlined />}
            onClick={() => {
              form.resetFields();
              form.setFieldsValue({ leaveType: 1 });
              setCreateOpen(true);
            }}
          >
            Tạo đơn nghỉ phép
          </Button>
        </Space>
      </div>

      {pendingCount > 0 && (
        <Row gutter={16} className="mb-4">
          <Col span={4}>
            <Statistic
              title="Đang chờ duyệt (trang này)"
              value={pendingCount}
              valueStyle={{ color: '#d48806' }}
            />
          </Col>
        </Row>
      )}

      <Table
        rowKey="leaveID"
        loading={loading}
        columns={columns}
        dataSource={leaves}
        pagination={{
          current: pagination.current,
          pageSize: pagination.pageSize,
          total: pagination.total,
          showSizeChanger: true,
          showTotal: (total) => `Tổng ${total} đơn nghỉ phép`,
          onChange: (page, pageSize) => fetchLeaves(page, pageSize),
        }}
      />

      {/* Modal tạo đơn */}
      <Modal
        title="Tạo đơn nghỉ phép mới"
        open={createOpen}
        onOk={handleCreate}
        onCancel={() => setCreateOpen(false)}
        confirmLoading={saving}
        okText="Gửi đơn"
        cancelText="Hủy"
      >
        <Form form={form} layout="vertical" className="mt-4">
          <Form.Item
            label="Nhân viên"
            name="employeeID"
            rules={[{ required: true, message: 'Vui lòng chọn nhân viên!' }]}
          >
            <Select
              showSearch
              optionFilterProp="label"
              placeholder="Chọn nhân viên"
              options={employees.map((e) => ({
                value: e.employeeID,
                label: `${e.employeeCode} - ${e.fullName}`,
              }))}
            />
          </Form.Item>

          <Form.Item
            label="Loại nghỉ phép"
            name="leaveType"
            rules={[{ required: true, message: 'Vui lòng chọn loại nghỉ phép!' }]}
          >
            <Select options={LEAVE_TYPES} />
          </Form.Item>

          <Form.Item
            label="Khoảng thời gian nghỉ"
            name="range"
            rules={[{ required: true, message: 'Vui lòng chọn khoảng thời gian!' }]}
          >
            <DatePicker.RangePicker
              className="w-full"
              format="DD/MM/YYYY"
              placeholder={['Từ ngày', 'Đến ngày']}
            />
          </Form.Item>

          <Form.Item label="Lý do" name="reason">
            <Input.TextArea rows={3} maxLength={500} placeholder="Nhập lý do nghỉ phép..." />
          </Form.Item>
        </Form>
      </Modal>

      {/* Modal chi tiết */}
      <Modal
        title="Chi tiết đơn nghỉ phép"
        open={Boolean(detailRecord)}
        onCancel={() => setDetailRecord(null)}
        footer={null}
        width={560}
      >
        {detailRecord && (
          <Descriptions column={1} bordered size="small" className="mt-4">
            <Descriptions.Item label="Nhân viên">
              {detailRecord.employeeFullName} ({detailRecord.employeeCode})
            </Descriptions.Item>
            <Descriptions.Item label="Loại nghỉ">
              {detailRecord.leaveTypeName}
            </Descriptions.Item>
            <Descriptions.Item label="Thời gian">
              {dayjs(detailRecord.fromDate).format('DD/MM/YYYY')} →{' '}
              {dayjs(detailRecord.toDate).format('DD/MM/YYYY')} ({detailRecord.numberOfDays} ngày)
            </Descriptions.Item>
            <Descriptions.Item label="Lý do">
              {detailRecord.reason || '-'}
            </Descriptions.Item>
            <Descriptions.Item label="Trạng thái">
              <Tag color={STATUS_MAP[detailRecord.status]?.color}>
                {detailRecord.statusName}
              </Tag>
            </Descriptions.Item>
            <Descriptions.Item label="Người duyệt">
              {detailRecord.approverName || '-'}
            </Descriptions.Item>
            <Descriptions.Item label="Ghi chú duyệt">
              {detailRecord.approverNote || '-'}
            </Descriptions.Item>
            <Descriptions.Item label="Thời gian duyệt">
              {detailRecord.approvedAt
                ? dayjs(detailRecord.approvedAt).format('DD/MM/YYYY HH:mm')
                : '-'}
            </Descriptions.Item>
          </Descriptions>
        )}
      </Modal>
    </Card>
  );
}
