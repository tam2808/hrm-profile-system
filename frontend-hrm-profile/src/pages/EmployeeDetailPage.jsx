import { useCallback, useEffect, useState } from 'react';
import {
  Card,
  Descriptions,
  Tabs,
  Table,
  Tag,
  Button,
  Space,
  Modal,
  Form,
  Input,
  DatePicker,
  Select,
  Popconfirm,
  Spin,
  Typography,
  message,
} from 'antd';
import {
  ArrowLeftOutlined,
  PlusOutlined,
  EditOutlined,
  DeleteOutlined,
  FileTextOutlined,
  ApartmentOutlined,
} from '@ant-design/icons';
import { useNavigate, useParams } from 'react-router-dom';
import dayjs from 'dayjs';
import axiosClient from '../api/axiosClient';
import { useAuth } from '../context/AuthContext';
import { getVietnameseErrorMessage } from '../utils/errorHelper';

const { Title, Text } = Typography;

export default function EmployeeDetailPage() {
  const { id } = useParams();
  const employeeId = Number(id);
  const navigate = useNavigate();
  const { canEdit } = useAuth();

  const [employee, setEmployee] = useState(null);
  const [loadingProfile, setLoadingProfile] = useState(true);
  const [positions, setPositions] = useState([]);

  // Tab 1: Quá trình công tác
  const [workHistories, setWorkHistories] = useState([]);
  const [loadingHistory, setLoadingHistory] = useState(false);
  const [historyModalOpen, setHistoryModalOpen] = useState(false);
  const [savingHistory, setSavingHistory] = useState(false);
  const [editingHistory, setEditingHistory] = useState(null);
  const [historyForm] = Form.useForm();

  // Tab 2: Kiêm nhiệm chức vụ
  const [employment, setEmployment] = useState(null);
  const [loadingEmployment, setLoadingEmployment] = useState(false);
  const [concurrentModalOpen, setConcurrentModalOpen] = useState(false);
  const [savingConcurrent, setSavingConcurrent] = useState(false);
  const [concurrentForm] = Form.useForm();

  const fetchEmployeeDetail = useCallback(async () => {
    setLoadingProfile(true);
    try {
      const res = await axiosClient.get(`/hrm/HrEmployees/${employeeId}`);
      setEmployee(res);
    } catch (error) {
      message.error(getVietnameseErrorMessage(error, 'Không thể tải thông tin nhân viên.'));
    } finally {
      setLoadingProfile(false);
    }
  }, [employeeId]);

  const fetchWorkHistories = useCallback(async () => {
    setLoadingHistory(true);
    try {
      const res = await axiosClient.get('/hrm/HrEmployeeWorkHistory', {
        params: { employeeID: employeeId, pageSize: 50 },
      });
      setWorkHistories(res.items || []);
    } catch (error) {
      message.error(getVietnameseErrorMessage(error, 'Không thể tải quá trình công tác.'));
    } finally {
      setLoadingHistory(false);
    }
  }, [employeeId]);

  const fetchEmployment = useCallback(async () => {
    setLoadingEmployment(true);
    try {
      const res = await axiosClient.get('/hrm/HrEmployeeEmployment', {
        params: { employeeId, pageSize: 10 },
      });
      setEmployment(res.items?.[0] || null);
    } catch (error) {
      message.error(getVietnameseErrorMessage(error, 'Không thể tải thông tin kiêm nhiệm.'));
    } finally {
      setLoadingEmployment(false);
    }
  }, [employeeId]);

  useEffect(() => {
    axiosClient
      .get('/hrm/CatalogPosition', { params: { pageSize: 100 } })
      .then((res) => setPositions(res.items || []))
      .catch(() => {});

    fetchEmployeeDetail();
    fetchWorkHistories();
    fetchEmployment();
  }, [fetchEmployeeDetail, fetchWorkHistories, fetchEmployment]);

  // ==================== Quá trình công tác ====================
  const openCreateHistoryModal = () => {
    setEditingHistory(null);
    historyForm.resetFields();
    setHistoryModalOpen(true);
  };

  const openEditHistoryModal = (record) => {
    setEditingHistory(record);
    historyForm.setFieldsValue({
      fromDate: record.fromDate ? dayjs(record.fromDate) : null,
      toDate: record.toDate ? dayjs(record.toDate) : null,
      unitName: record.unitName,
      positionID: record.positionID,
      decisionFileName: record.decisionFileName,
      decisionFilePath: record.decisionFilePath,
    });
    setHistoryModalOpen(true);
  };

  const handleSaveHistory = async () => {
    try {
      const values = await historyForm.validateFields();
      setSavingHistory(true);

      const payload = {
        employeeID: employeeId,
        fromDate: values.fromDate.format('YYYY-MM-DDTHH:mm:ss'),
        toDate: values.toDate ? values.toDate.format('YYYY-MM-DDTHH:mm:ss') : null,
        unitName: values.unitName,
        positionID: values.positionID,
        decisionFileName: values.decisionFileName || null,
        decisionFilePath: values.decisionFilePath || null,
      };

      if (editingHistory) {
        await axiosClient.put(`/hrm/HrEmployeeWorkHistory/${editingHistory.workHistoryID}`, payload);
        message.success('Cập nhật quá trình công tác thành công!');
      } else {
        await axiosClient.post('/hrm/HrEmployeeWorkHistory', payload);
        message.success('Thêm quá trình công tác thành công!');
      }

      setHistoryModalOpen(false);
      fetchWorkHistories();
    } catch (error) {
      if (error?.errorFields) return;
      message.error(getVietnameseErrorMessage(error));
    } finally {
      setSavingHistory(false);
    }
  };

  const handleDeleteHistory = async (workHistoryID) => {
    try {
      await axiosClient.delete(`/hrm/HrEmployeeWorkHistory/${workHistoryID}`);
      message.success('Đã xóa mềm quá trình công tác!');
      fetchWorkHistories();
    } catch (error) {
      message.error(getVietnameseErrorMessage(error));
    }
  };

  const workHistoryColumns = [
    {
      title: 'Thời gian',
      key: 'period',
      width: 220,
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
      render: (val) => <Tag color="blue">{val}</Tag>,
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
    ...(canEdit
      ? [
          {
            title: 'Thao tác',
            key: 'actions',
            width: 150,
            render: (_, record) => (
              <Space>
                <Button size="small" icon={<EditOutlined />} onClick={() => openEditHistoryModal(record)}>
                  Sửa
                </Button>
                <Popconfirm
                  title="Xóa quá trình công tác?"
                  description="Bản ghi sẽ được đánh dấu xóa mềm."
                  okText="Xóa"
                  cancelText="Hủy"
                  onConfirm={() => handleDeleteHistory(record.workHistoryID)}
                >
                  <Button size="small" danger icon={<DeleteOutlined />} />
                </Popconfirm>
              </Space>
            ),
          },
        ]
      : []),
  ];

  // ==================== Kiêm nhiệm chức vụ ====================
  const openConcurrentModal = () => {
    concurrentForm.setFieldsValue({
      positionID: employment?.positionID ?? employee?.positionID,
      ConcurrentPositionIDs: employment?.concurrentPositionIDs || [],
    });
    setConcurrentModalOpen(true);
  };

  const handleSaveConcurrent = async () => {
    try {
      const values = await concurrentForm.validateFields();
      setSavingConcurrent(true);

      const payload = {
        employeeID: employeeId,
        positionID: values.positionID,
        isActived: true,
        ConcurrentPositionIDs: values.ConcurrentPositionIDs || [],
      };

      if (employment) {
        await axiosClient.put(`/hrm/HrEmployeeEmployment/${employment.employmentID}`, payload);
      } else {
        await axiosClient.post('/hrm/HrEmployeeEmployment', payload);
      }

      message.success('Cập nhật chức vụ kiêm nhiệm thành công!');
      setConcurrentModalOpen(false);
      fetchEmployment();
    } catch (error) {
      if (error?.errorFields) return;
      message.error(getVietnameseErrorMessage(error));
    } finally {
      setSavingConcurrent(false);
    }
  };

  if (loadingProfile) {
    return (
      <div className="flex justify-center py-16">
        <Spin size="large" />
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <Button icon={<ArrowLeftOutlined />} onClick={() => navigate('/employees')}>
          Quay lại danh sách
        </Button>
      </div>

      {/* Card thông tin cơ bản nhân viên */}
      <Card className="shadow-sm rounded-xl">
        <Title level={4} className="!mb-4">
          Hồ sơ chi tiết: {employee?.fullName}
        </Title>
        <Descriptions bordered column={{ xs: 1, sm: 2, md: 3 }} size="small">
          <Descriptions.Item label="Mã nhân viên">
            <Tag color="blue">{employee?.employeeCode}</Tag>
          </Descriptions.Item>
          <Descriptions.Item label="Họ và tên">{employee?.fullName}</Descriptions.Item>
          <Descriptions.Item label="Ngày sinh">
            {employee?.dateOfBirth ? dayjs(employee.dateOfBirth).format('DD/MM/YYYY') : '-'}
          </Descriptions.Item>
          <Descriptions.Item label="Giới tính">
            {employee?.genderID === 1 ? 'Nam' : employee?.genderID === 2 ? 'Nữ' : '-'}
          </Descriptions.Item>
          <Descriptions.Item label="Học vị">{employee?.degreeName || '-'}</Descriptions.Item>
          <Descriptions.Item label="Đơn vị">{employee?.unitName || '-'}</Descriptions.Item>
          <Descriptions.Item label="Chức vụ chính">{employee?.positionName || '-'}</Descriptions.Item>
          <Descriptions.Item label="Điện thoại">{employee?.phone || '-'}</Descriptions.Item>
          <Descriptions.Item label="Email">{employee?.email || '-'}</Descriptions.Item>
        </Descriptions>
      </Card>

      {/* Tabs Quá trình công tác & Kiêm nhiệm chức vụ */}
      <Card className="shadow-sm rounded-xl">
        <Tabs
          items={[
            {
              key: 'work-history',
              label: 'Quá trình công tác',
              children: (
                <div>
                  <div className="flex justify-between items-center mb-3">
                    <Text type="secondary">Lịch sử điều động, bổ nhiệm và đơn vị công tác</Text>
                    {canEdit && (
                      <Button type="primary" icon={<PlusOutlined />} onClick={openCreateHistoryModal}>
                        Thêm quá trình công tác
                      </Button>
                    )}
                  </div>
                  <Table
                    rowKey="workHistoryID"
                    loading={loadingHistory}
                    columns={workHistoryColumns}
                    dataSource={workHistories}
                    pagination={false}
                  />
                </div>
              ),
            },
            {
              key: 'concurrent-positions',
              label: 'Kiêm nhiệm chức vụ',
              children: (
                <Spin spinning={loadingEmployment}>
                  <div className="flex flex-wrap justify-between items-center gap-3 mb-4">
                    <div>
                      <Text strong className="block mb-1">
                        Chức vụ chính:{' '}
                        <Tag color="blue">{employment?.positionName || employee?.positionName || 'Chưa thiết lập'}</Tag>
                      </Text>
                      <Text type="secondary">Danh sách các chức vụ đang kiêm nhiệm hiện tại</Text>
                    </div>
                    {canEdit && (
                      <Button type="primary" icon={<ApartmentOutlined />} onClick={openConcurrentModal}>
                        Cập nhật kiêm nhiệm
                      </Button>
                    )}
                  </div>

                  <div className="p-4 bg-slate-50 rounded-lg border border-slate-200">
                    {employment?.concurrentPositions?.length > 0 ? (
                      <Space wrap size={[8, 8]}>
                        {employment.concurrentPositions.map((cp) => (
                          <Tag key={cp.positionID} color="purple" className="text-sm px-3 py-1">
                            {cp.positionName}
                          </Tag>
                        ))}
                      </Space>
                    ) : (
                      <Text type="secondary">Nhân viên hiện chưa có chức vụ kiêm nhiệm nào.</Text>
                    )}
                  </div>
                </Spin>
              ),
            },
          ]}
        />
      </Card>

      {/* Modal Thêm/Sửa Quá trình công tác */}
      <Modal
        title={editingHistory ? 'Cập nhật quá trình công tác' : 'Thêm mới quá trình công tác'}
        open={historyModalOpen}
        onOk={handleSaveHistory}
        onCancel={() => setHistoryModalOpen(false)}
        confirmLoading={savingHistory}
        okText="Lưu"
        cancelText="Hủy"
      >
        <Form form={historyForm} layout="vertical" className="mt-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-x-4">
            <Form.Item
              label="Từ ngày"
              name="fromDate"
              rules={[{ required: true, message: 'Vui lòng chọn ngày bắt đầu!' }]}
            >
              <DatePicker className="w-full" format="DD/MM/YYYY" />
            </Form.Item>

            <Form.Item
              label="Đến ngày (để trống nếu là Hiện tại)"
              name="toDate"
              dependencies={['fromDate']}
              rules={[
                ({ getFieldValue }) => ({
                  validator(_, value) {
                    const from = getFieldValue('fromDate');
                    if (!value || !from || value.isAfter(from, 'day')) {
                      return Promise.resolve();
                    }
                    return Promise.reject(new Error('Ngày kết thúc phải lớn hơn ngày bắt đầu!'));
                  },
                }),
              ]}
            >
              <DatePicker className="w-full" format="DD/MM/YYYY" />
            </Form.Item>
          </div>

          <Form.Item
            label="Đơn vị công tác"
            name="unitName"
            rules={[
              { required: true, message: 'Vui lòng nhập đơn vị công tác!' },
              { max: 256, message: 'Tối đa 256 ký tự!' },
            ]}
          >
            <Input placeholder="Nhập tên đơn vị công tác (tự do)" />
          </Form.Item>

          <Form.Item
            label="Chức vụ"
            name="positionID"
            rules={[{ required: true, message: 'Vui lòng chọn chức vụ!' }]}
          >
            <Select
              placeholder="Chọn chức vụ"
              options={positions.map((p) => ({ value: p.chucVuId, label: p.name }))}
            />
          </Form.Item>

          <Form.Item label="Tên tệp quyết định" name="decisionFileName">
            <Input placeholder="Ví dụ: QD_BoNhiem_2025.pdf" />
          </Form.Item>

          <Form.Item label="Đường dẫn tệp quyết định" name="decisionFilePath">
            <Input placeholder="Ví dụ: /uploads/decisions/qd_2025.pdf" />
          </Form.Item>
        </Form>
      </Modal>

      {/* Modal Cập nhật Kiêm nhiệm chức vụ */}
      <Modal
        title="Cập nhật chức vụ kiêm nhiệm"
        open={concurrentModalOpen}
        onOk={handleSaveConcurrent}
        onCancel={() => setConcurrentModalOpen(false)}
        confirmLoading={savingConcurrent}
        okText="Lưu thay đổi"
        cancelText="Hủy"
      >
        <Form form={concurrentForm} layout="vertical" className="mt-4">
          <Form.Item
            label="Chức vụ chính"
            name="positionID"
            rules={[{ required: true, message: 'Vui lòng chọn chức vụ chính!' }]}
          >
            <Select
              placeholder="Chọn chức vụ chính"
              options={positions.map((p) => ({ value: p.chucVuId, label: p.name }))}
            />
          </Form.Item>

          <Form.Item
            label="Các chức vụ kiêm nhiệm (ConcurrentPositionIDs)"
            name="ConcurrentPositionIDs"
          >
            <Select
              mode="multiple"
              allowClear
              placeholder="Chọn các chức vụ kiêm nhiệm"
              options={positions.map((p) => ({ value: p.chucVuId, label: p.name }))}
            />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
}
