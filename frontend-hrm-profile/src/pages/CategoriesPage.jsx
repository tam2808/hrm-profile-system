import { useCallback, useEffect, useState } from 'react';
import {
  Card,
  Tabs,
  Table,
  Button,
  Input,
  Space,
  Modal,
  Form,
  Switch,
  Tag,
  Popconfirm,
  Typography,
  message,
} from 'antd';
import { PlusOutlined, EditOutlined, DeleteOutlined, SearchOutlined } from '@ant-design/icons';
import axiosClient from '../api/axiosClient';
import { useAuth } from '../context/AuthContext';
import { getVietnameseErrorMessage } from '../utils/errorHelper';

const { Title } = Typography;

const CATEGORY_TABS = [
  {
    key: 'unit-group',
    label: 'Nhóm đơn vị',
    endpoint: '/hrm/CatalogUnitGroup',
    idField: 'cugID',
    mode: 'unitGroup',
    nameMax: 100,
  },
  {
    key: 'degree',
    label: 'Học vị',
    endpoint: '/hrm/CatalogDegree',
    idField: 'hocViID',
    mode: 'nameOnly',
    nameMax: 100,
  },
  {
    key: 'training',
    label: 'Phân loại đào tạo',
    endpoint: '/hrm/HrTrainingClassification',
    idField: 'id',
    mode: 'codeName',
    nameMax: 128,
  },
  {
    key: 'salary-rank',
    label: 'Ngạch lương',
    endpoint: '/hrm/HrSalaryRank',
    idField: 'id',
    mode: 'codeName',
    nameMax: 128,
  },
  {
    key: 'salary-group',
    label: 'Nhóm lương',
    endpoint: '/hrm/HrSalaryGroup',
    idField: 'id',
    mode: 'codeName',
    nameMax: 128,
  },
  {
    key: 'salary-step',
    label: 'Bậc lương',
    endpoint: '/hrm/HrSalaryStep',
    idField: 'id',
    mode: 'codeName',
    nameMax: 128,
  },
];

export default function CategoriesPage() {
  const { canEdit } = useAuth();
  const [activeKey, setActiveKey] = useState('unit-group');
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [keyword, setKeyword] = useState('');
  const [pagination, setPagination] = useState({ current: 1, pageSize: 10, total: 0 });

  const [modalOpen, setModalOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [editingRecord, setEditingRecord] = useState(null);
  const [form] = Form.useForm();

  const currentTab = CATEGORY_TABS.find((t) => t.key === activeKey) || CATEGORY_TABS[0];

  const fetchData = useCallback(
    async (page = 1, pageSize = 10, search = '') => {
      setLoading(true);
      try {
        const res = await axiosClient.get(currentTab.endpoint, {
          params: { keyword: search || undefined, page, pageSize, includeInactive: true },
        });
        setData(res.items || []);
        setPagination({ current: res.page, pageSize: res.pageSize, total: res.totalCount });
      } catch (error) {
        message.error(getVietnameseErrorMessage(error, 'Không thể tải dữ liệu danh mục.'));
      } finally {
        setLoading(false);
      }
    },
    [currentTab.endpoint]
  );

  useEffect(() => {
    setKeyword('');
    fetchData(1, 10, '');
  }, [activeKey, fetchData]);

  const openCreateModal = () => {
    setEditingRecord(null);
    form.resetFields();
    form.setFieldsValue({ isActived: true, cugActived: true });
    setModalOpen(true);
  };

  const openEditModal = (record) => {
    setEditingRecord(record);
    if (currentTab.mode === 'unitGroup') {
      form.setFieldsValue({ cugName: record.cugName, cugActived: record.cugActived });
    } else if (currentTab.mode === 'nameOnly') {
      form.setFieldsValue({ name: record.name });
    } else {
      form.setFieldsValue({ code: record.code, name: record.name, isActived: record.isActived ?? true });
    }
    setModalOpen(true);
  };

  const handleSave = async () => {
    try {
      const values = await form.validateFields();
      setSaving(true);
      const id = editingRecord?.[currentTab.idField];

      if (editingRecord) {
        await axiosClient.put(`${currentTab.endpoint}/${id}`, values);
        message.success(`Cập nhật ${currentTab.label.toLowerCase()} thành công!`);
      } else {
        await axiosClient.post(currentTab.endpoint, values);
        message.success(`Thêm mới ${currentTab.label.toLowerCase()} thành công!`);
      }

      setModalOpen(false);
      fetchData(pagination.current, pagination.pageSize, keyword);
    } catch (error) {
      if (error?.errorFields) return;
      message.error(getVietnameseErrorMessage(error));
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (record) => {
    try {
      const id = record[currentTab.idField];
      await axiosClient.delete(`${currentTab.endpoint}/${id}`);
      message.success(`Đã xóa ${currentTab.label.toLowerCase()}!`);
      fetchData(pagination.current, pagination.pageSize, keyword);
    } catch (error) {
      message.error(getVietnameseErrorMessage(error));
    }
  };

  const buildColumns = () => {
    const cols = [
      {
        title: 'ID',
        dataIndex: currentTab.idField,
        width: 80,
      },
    ];

    if (currentTab.mode === 'codeName') {
      cols.push({
        title: 'Mã danh mục',
        dataIndex: 'code',
        width: 160,
        render: (val) => <Tag color="blue">{val}</Tag>,
      });
    }

    cols.push({
      title: currentTab.mode === 'unitGroup' ? 'Tên nhóm đơn vị' : 'Tên danh mục',
      dataIndex: currentTab.mode === 'unitGroup' ? 'cugName' : 'name',
    });

    if (currentTab.mode !== 'nameOnly') {
      const activeField = currentTab.mode === 'unitGroup' ? 'cugActived' : 'isActived';
      cols.push({
        title: 'Trạng thái',
        dataIndex: activeField,
        width: 140,
        render: (val) =>
          val ? <Tag color="green">Đang hoạt động</Tag> : <Tag color="default">Ngừng sử dụng</Tag>,
      });
    }

    if (canEdit) {
      cols.push({
        title: 'Thao tác',
        key: 'actions',
        width: 160,
        render: (_, record) => (
          <Space>
            <Button size="small" icon={<EditOutlined />} onClick={() => openEditModal(record)}>
              Sửa
            </Button>
            <Popconfirm
              title="Xác nhận xóa?"
              description="Bạn có chắc chắn muốn xóa bản ghi này?"
              okText="Xóa"
              cancelText="Hủy"
              onConfirm={() => handleDelete(record)}
            >
              <Button size="small" danger icon={<DeleteOutlined />}>
                Xóa
              </Button>
            </Popconfirm>
          </Space>
        ),
      });
    }

    return cols;
  };

  return (
    <Card className="shadow-sm rounded-xl">
      <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
        <Title level={4} className="!m-0">
          Quản lý Danh mục nền HRM
        </Title>
        {canEdit && (
          <Button type="primary" icon={<PlusOutlined />} onClick={openCreateModal}>
            Thêm {currentTab.label}
          </Button>
        )}
      </div>

      <Tabs
        activeKey={activeKey}
        onChange={setActiveKey}
        items={CATEGORY_TABS.map((t) => ({ key: t.key, label: t.label }))}
      />

      <div className="mb-4 flex gap-2 max-w-md">
        <Input
          allowClear
          prefix={<SearchOutlined className="text-slate-400" />}
          placeholder={`Tìm kiếm ${currentTab.label.toLowerCase()}...`}
          value={keyword}
          onChange={(e) => setKeyword(e.target.value)}
          onPressEnter={() => fetchData(1, pagination.pageSize, keyword)}
        />
        <Button type="primary" ghost onClick={() => fetchData(1, pagination.pageSize, keyword)}>
          Tìm
        </Button>
      </div>

      <Table
        rowKey={currentTab.idField}
        loading={loading}
        columns={buildColumns()}
        dataSource={data}
        pagination={{
          current: pagination.current,
          pageSize: pagination.pageSize,
          total: pagination.total,
          showSizeChanger: true,
          showTotal: (total) => `Tổng ${total} bản ghi`,
          onChange: (page, pageSize) => fetchData(page, pageSize, keyword),
        }}
      />

      <Modal
        title={editingRecord ? `Cập nhật ${currentTab.label}` : `Thêm mới ${currentTab.label}`}
        open={modalOpen}
        onOk={handleSave}
        onCancel={() => setModalOpen(false)}
        confirmLoading={saving}
        okText="Lưu"
        cancelText="Hủy"
      >
        <Form form={form} layout="vertical" className="mt-4">
          {currentTab.mode === 'codeName' && (
            <Form.Item
              label="Mã danh mục"
              name="code"
              rules={[
                { required: true, message: 'Vui lòng nhập mã danh mục!' },
                { max: 32, message: 'Mã danh mục tối đa 32 ký tự!' },
              ]}
            >
              <Input placeholder="Ví dụ: XUAT_SAC" />
            </Form.Item>
          )}

          {currentTab.mode === 'unitGroup' ? (
            <>
              <Form.Item
                label="Tên nhóm đơn vị"
                name="cugName"
                rules={[
                  { required: true, message: 'Vui lòng nhập tên nhóm đơn vị!' },
                  { max: 100, message: 'Tên nhóm đơn vị tối đa 100 ký tự!' },
                ]}
              >
                <Input placeholder="Nhập tên nhóm đơn vị" />
              </Form.Item>
              <Form.Item label="Trạng thái hoạt động" name="cugActived" valuePropName="checked">
                <Switch checkedChildren="Hoạt động" unCheckedChildren="Ngừng" />
              </Form.Item>
            </>
          ) : (
            <>
              <Form.Item
                label="Tên danh mục"
                name="name"
                rules={[
                  { required: true, message: 'Vui lòng nhập tên danh mục!' },
                  { max: currentTab.nameMax, message: `Tên tối đa ${currentTab.nameMax} ký tự!` },
                ]}
              >
                <Input placeholder="Nhập tên danh mục" />
              </Form.Item>
              {currentTab.mode === 'codeName' && (
                <Form.Item label="Trạng thái hoạt động" name="isActived" valuePropName="checked">
                  <Switch checkedChildren="Hoạt động" unCheckedChildren="Ngừng" />
                </Form.Item>
              )}
            </>
          )}
        </Form>
      </Modal>
    </Card>
  );
}
